using UnityEngine;

// Cada apoyo queda en el mundo mientras la otra pierna avanza.
// Las medidas corresponden al modelo en ModelarPresencias.Cuerpo.
public sealed class PasoPresencia
{
    readonly Transform raiz, muslo, rodilla, bota;
    readonly Vector3 caderaBase, rotulaBase, tobilloBase;
    readonly float lado, largoA, largoB;
    Vector3 origen, destino;
    Quaternion giroInicial, giroFinal;
    public Vector3 Pie { get; private set; }
    public Quaternion Rumbo { get; private set; }
    public Transform Muslo => muslo;
    public Transform Rodilla => rodilla;
    public Transform Bota => bota;

    public PasoPresencia(Transform cuerpo, bool grande, int signo, string sufijo)
    {
        raiz=cuerpo;
        lado=signo;
        caderaBase=new Vector3(lado*(grande?.22f:.12f),grande?1.18f:1.05f,0);
        rotulaBase=new Vector3(lado*(grande?.285f:.149f),.601f,.048f);
        tobilloBase=new Vector3(lado*(grande?.28f:.117f),.126f,.06f);
        largoA=Vector3.Distance(caderaBase,rotulaBase);
        largoB=Vector3.Distance(rotulaBase,tobilloBase);
        muslo=GestoPresencia.Eje(raiz,"Cadera"+sufijo,caderaBase);
        rodilla=GestoPresencia.Eje(muslo,"Rodilla"+sufijo,rotulaBase-caderaBase);
        bota=GestoPresencia.Eje(rodilla,"Tobillo"+sufijo,tobilloBase-rotulaBase);
        Plantar();
    }

    public void Plantar()
    {
        Pie=raiz.TransformPoint(tobilloBase);
        Rumbo=raiz.rotation;
    }

    public float ErrorApoyo()
    {
        return Vector3.Distance(Pie,raiz.TransformPoint(tobilloBase)) +
            Quaternion.Angle(Rumbo,raiz.rotation)*.003f;
    }

    public void Levantar()
    {
        origen=Pie;
        giroInicial=Rumbo;
    }

    public void Balancear(float u,float duracion,float velocidad,float giro,float alzado,float dt)
    {
        // Anticipar medio apoyo al aterrizar. Al final del arco dejamos de corregir
        // el objetivo para que el contacto no arrastre la punta sobre el suelo.
        float anticipar=duracion*(1.48f-u);
        float extra=Mathf.Clamp(giro*anticipar,-61,61);
        Quaternion orientacion=Quaternion.AngleAxis(extra,Vector3.up)*raiz.rotation;
        Vector3 avance=Quaternion.AngleAxis(extra*.48f,Vector3.up)*raiz.forward;
        Vector3 punto=raiz.position + orientacion*tobilloBase + avance*(velocidad*anticipar);
        float ajuste=u<=0?1:(1-Mathf.Exp(-23*dt))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.58f,.97f,u)));
        destino=Vector3.Lerp(destino,punto,ajuste);
        giroFinal=Quaternion.Slerp(giroFinal,orientacion,ajuste);
        float arco=Mathf.Sin(Mathf.PI*u);
        float peso=arco*arco;
        float altura=alzado*Mathf.Clamp01(Vector3.Distance(destino,origen)*2.7f);
        float fraccion=u*u*(3-2*u);
        Pie=Vector3.Lerp(origen,destino,fraccion)+Vector3.up*(altura*peso)
            +raiz.right*(lado*.032f*peso);
        float talon=(15*Mathf.Cos(u*Mathf.PI)+4)*peso*altura/.145f;
        Rumbo=Quaternion.Slerp(giroInicial,giroFinal,fraccion)*Quaternion.Euler(talon,0,0);
    }

    public void Muestrear(float fase,float amplitud,float longitud)
    {
        // Pose independiente del historial para el rodaje del tráiler.
        float u=Mathf.Clamp01((fase-.5f)*2);
        float altura=Mathf.Sin(Mathf.PI*u);
        float z=fase<.5f?1-fase*4:Mathf.SmoothStep(-1,1,u);
        Pie=raiz.TransformPoint(tobilloBase+new Vector3(0,.15f*altura*altura,z*longitud*.25f)*amplitud);
        Rumbo=raiz.rotation*Quaternion.Euler(altura*10*amplitud,0,0);
    }

    public float BajadaNecesaria(Vector3 cadera)
    {
        Vector3 v=raiz.InverseTransformPoint(Pie)-caderaBase-cadera;
        float alcance=largoA+largoB-.006f;
        float vertical=Mathf.Sqrt(Mathf.Max(.01f,alcance*alcance-v.x*v.x-v.z*v.z));
        return Mathf.Max(0,-v.y-vertical);
    }

    public void Resolver(Vector3 pelvis)
    {
        Vector3 cadera=caderaBase+pelvis;
        Vector3 v=raiz.InverseTransformPoint(Pie)-cadera;
        float d=Mathf.Clamp(v.magnitude,Mathf.Abs(largoA-largoB)+.001f,largoA+largoB-.0001f);
        Vector3 eje=v.normalized;
        Vector3 polo=Vector3.ProjectOnPlane(new Vector3(lado*.19f,0,1),eje).normalized;
        float a=(largoA*largoA-largoB*largoB+d*d)/(2*d);
        Vector3 femur=eje*a+polo*Mathf.Sqrt(Mathf.Max(0,largoA*largoA-a*a));
        Vector3 tibia=eje*d-femur;
        muslo.localPosition=cadera;
        muslo.localRotation=Quaternion.FromToRotation(rotulaBase-caderaBase,femur);
        rodilla.localRotation=Quaternion.Inverse(muslo.localRotation)*Quaternion.FromToRotation(tobilloBase-rotulaBase,tibia);
        bota.rotation=Rumbo;
    }
}
