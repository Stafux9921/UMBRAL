using System.Collections.Generic;
using UnityEngine;

// La raíz pertenece a la IA. El peso, las articulaciones y la mirada se resuelven
// después del desplazamiento, a partir de la velocidad y el giro observados.
public sealed class GestoPresencia
{
    readonly Transform torso, cara, raiz, mandibula;
    readonly Transform[] brazos=new Transform[2], codos=new Transform[2],
        manos=new Transform[2], faldones=new Transform[2];
    readonly PasoPresencia[] pies=new PasoPresencia[2];
    readonly List<Mesh> copias=new();
    readonly Quaternion baseCara;
    readonly bool grande;
    readonly AudioSource pasos;
    readonly float tono,volumen;
    Vector3 anterior;
    float yawAnterior, fase, marcha, alerta, dolor, preparacion, inclinacion, vaiven, flexion;
    float progreso, duracion, velocidad, giro;
    float oscilacion, amplitud;
    int enAire=-1, siguiente;

    public GestoPresencia(Transform cuerpo, AudioSource audio)
    {
        raiz=cuerpo;
        pasos=audio;
        if(pasos){ tono=pasos.pitch; volumen=pasos.volume; }
        grande=cuerpo.Find("Capucha encorvada");
        torso=Eje(cuerpo,"Columna",new(0,1.13f,0));
        for(int i=0;i<2;i++)
        {
            int s=i*2-1;
            string lado=i==0?" izq":" der";
            pies[i]=new PasoPresencia(cuerpo,grande,s,lado);
            brazos[i]=Eje(cuerpo,"Húmero"+lado,new(s*(grande?.715f:.239f),grande?2.1f:1.91f,-.08f));
            codos[i]=Eje(cuerpo,"Codo"+lado,new(s*(grande?.91f:.334f),grande?1.39f:1.33f,-.061f));
            manos[i]=Eje(cuerpo,"Muñeca"+lado,new(s*(grande?.86f:.31f),(grande?.81f:.72f)+i*.06f,grande?.26f:.138f));
            faldones[i]=Eje(cuerpo,"Dobladillo"+lado,new(0,1.35f,.09f));
        }
        cara=cuerpo.Find(grande?"Capucha encorvada":"Rostro inclinado");
        baseCara=cara.localRotation;
        mandibula=cara.Find("Mandíbula");
        for(int j=cuerpo.childCount-1;j>=0;j--)
        {
            Transform h=cuerpo.GetChild(j);
            if(h!=cara && !h.TryGetComponent<MeshFilter>(out _)) continue;
            string n=h.name;
            int i=n.Contains("izquierd")?0:1;
            if(n.StartsWith("Muslo")||n.StartsWith("Pantalón"))
                Articular(h,pies[i].Muslo,pies[i].Rodilla,.601f,.078f);
            else if(n.StartsWith("Manga")||n.StartsWith("Brazo")||n.StartsWith("Puño"))
                Articular(h,brazos[i],codos[i],grande?1.39f:1.33f,.116f);
            else if(n.StartsWith("Zapato")||n.StartsWith("Bota")) h.SetParent(pies[i].Bota,true);
            else if(n.StartsWith("Dedos")) h.SetParent(manos[i],true);
            else if(n.StartsWith("Faldón")) h.SetParent(faldones[i],true);
            else h.SetParent(torso,true);
        }
        for(int i=0;i<2;i++)
        {
            manos[i].SetParent(codos[i],true);
            codos[i].SetParent(brazos[i],true);
            brazos[i].SetParent(torso,true);
            faldones[i].SetParent(torso,true);
        }
        Reiniciar();
    }

    internal static Transform Eje(Transform padre,string nombre,Vector3 p)
    {
        var t=new GameObject(nombre).transform;
        t.SetParent(padre,false);
        t.localPosition=p;
        return t;
    }

    // Las mallas de brea y cables atraviesan la articulación. Las ponderamos una
    // sola vez en la pose de reposo. El renderizador de Unity deforma la superficie.
    void Articular(Transform miembro,Transform arriba,Transform abajo,float centro,float radio)
    {
        var original=miembro.GetComponent<MeshRenderer>();
        var fuente=miembro.GetComponent<MeshFilter>().sharedMesh;
        var m=Object.Instantiate(fuente);
        copias.Add(m);
        var v=m.vertices;
        var pesos=new BoneWeight[v.Length];
        for(int j=0;j<v.Length;j++)
        {
            float f=Mathf.SmoothStep(0,1,Mathf.InverseLerp(centro-radio,centro+radio,v[j].y));
            bool alto=f>=.5f;
            pesos[j]=new BoneWeight{boneIndex0=alto?0:1,boneIndex1=alto?1:0,
                weight0=alto?f:1-f,weight1=alto?1-f:f};
        }
        Matrix4x4 origen=miembro.localToWorldMatrix;
        m.bindposes=new[]{arriba.worldToLocalMatrix*origen,abajo.worldToLocalMatrix*origen};
        m.boneWeights=pesos;
        var piel=Eje(miembro,"Articulación",Vector3.zero).gameObject.AddComponent<SkinnedMeshRenderer>();
        piel.gameObject.layer=miembro.gameObject.layer;
        piel.sharedMesh=m;
        piel.bones=new[]{arriba,abajo};
        piel.rootBone=raiz;
        piel.quality=SkinQuality.Bone2;
        piel.sharedMaterial=original.sharedMaterial;
        piel.localBounds=new Bounds(new Vector3(0,1.35f,.2f),new Vector3(3.6f,3.4f,4.3f));
        original.enabled=false;
    }

    public void Liberar()
    {
        foreach(var m in copias) if(m) Object.Destroy(m);
        copias.Clear();
    }

    public void Reiniciar()
    {
        anterior=raiz.position;
        yawAnterior=raiz.eulerAngles.y;
        fase=marcha=alerta=dolor=preparacion=inclinacion=vaiven=flexion=0;
        velocidad=giro=progreso=oscilacion=amplitud=0;
        enAire=-1;
        siguiente=0;
        foreach(var pie in pies)pie.Plantar();
        if(pasos) pasos.Stop();
    }

    static float Suavizar(float desde,float hasta,float k,float dt)
        => Mathf.Lerp(desde,hasta,1-Mathf.Exp(-k*dt));

    public void Avanzar(bool atacando,bool aturdida,bool cargando)
    {
        float dt=Time.deltaTime;
        if(dt<=0)return;
        float metros=Vector3.Distance(raiz.position,anterior);
        float grados=Mathf.DeltaAngle(yawAnterior,raiz.eulerAngles.y);
        if(metros>Mathf.Max(.55f,dt*4.5f) || Mathf.Abs(grados)>Mathf.Max(58,dt*380))
        {
            Reiniciar();
            metros=grados=0;
        }
        anterior=raiz.position;
        yawAnterior=raiz.eulerAngles.y;
        velocidad=Suavizar(velocidad,metros/dt,25,dt);
        giro=Suavizar(giro,grados/dt,19,dt);
        float actividad=Mathf.Clamp01(velocidad/(grande?1.32f:1.62f)+Mathf.Abs(giro)/360);
        marcha=Suavizar(marcha,actividad,9,dt);
        alerta=Suavizar(alerta,atacando?1:0,atacando?8:4.5f,dt);
        preparacion=Suavizar(preparacion,cargando?1:0,11,dt);
        dolor=Suavizar(dolor,aturdida?1:0,aturdida?12:5,dt);
        inclinacion=Suavizar(inclinacion,Mathf.Clamp(giro/180,-1,1),8,dt);

        // El giro también necesita apoyos, incluso sin desplazamiento de la raíz.
        if(enAire<0)
        {
            float a=pies[0].ErrorApoyo(), b=pies[1].ErrorApoyo();
            bool quieta=velocidad<.07f && Mathf.Abs(giro)<8;
            if(!quieta || Mathf.Max(a,b)>.062f)
            {
                enAire=quieta?(a>b?0:1):siguiente;
                siguiente=1-enAire;
                float largo=grande?.65f:.57f;
                float impulso=Mathf.InverseLerp(1.4f,3.1f,velocidad);
                duracion=quieta?.215f:Mathf.Clamp((largo+impulso*.19f)/Mathf.Max(.1f,velocidad),.215f,grande?.49f:.385f);
                if(Mathf.Abs(giro)>36)duracion=Mathf.Min(duracion,Mathf.Clamp(42/Mathf.Abs(giro),.2f,.34f));
                if(Mathf.Max(a,b)<.11f)duracion*=.77f;
                progreso=0;
                pies[enAire].Levantar();
                pies[enAire].Balancear(0,duracion,velocidad,giro,0,dt);
            }
        }
        if(enAire>=0)
        {
            var pie=pies[enAire];
            float estirada=pies[siguiente].ErrorApoyo();
            float velocidadPaso=Mathf.Max(1/duracion,velocidad/(grande?.77f:.69f));
            float alcanzar=Mathf.SmoothStep(1,1.58f,Mathf.InverseLerp(.36f,.62f,estirada));
            progreso=Mathf.Min(1,progreso+dt*velocidadPaso*alcanzar);
            float alzada=(grande?.137f:.109f)+alerta*.079f;
            pie.Balancear(progreso,1/velocidadPaso,velocidad,giro,alzada,dt);
            fase=(enAire+progreso)*.5f;
            if(progreso>=1)
            {
                if(pasos && marcha>.18f)
                {
                    pasos.pitch=tono*(.958f+enAire*.06f+alerta*.13f);
                    pasos.volume=volumen*Mathf.Lerp(.45f,1,marcha);
                    pasos.Play();
                }
                enAire=-1;
            }
        }
        float lado=Mathf.Sin(fase*Mathf.PI*2)*marcha;
        vaiven=Suavizar(vaiven,lado,16,dt);
        Animar(Time.time,fase,marcha,alerta,dolor,vaiven,inclinacion,preparacion,dt);
    }

    // Interfaz de muestreo directo del tráiler, sin integrar tiempo ni reproducir pisadas.
    public void Posar(float t,float ciclo,float andar,float acecho,float dolor=0)
    {
        for(int i=0;i<2;i++) pies[i].Muestrear(Mathf.Repeat(ciclo+.5f*i,1),andar,grande?1.72f:1.26f);
        Animar(t,ciclo+.5f,andar,acecho,dolor,-Mathf.Sin(ciclo*Mathf.PI*2)*andar,0,0,0);
    }

    void Animar(float t,float ciclo,float andar,float acecho,float dolor,float balance,float virar,float carga,float dt)
    {
        float angulo=ciclo*2*Mathf.PI;
        // Los brazos y tórax amortiguan incluso el último paso de ajuste al detenerse.
        float onda=Mathf.Cos(angulo)*andar;
        if(dt>0)
        {
            oscilacion=Suavizar(oscilacion,onda,21,dt);
            amplitud=Suavizar(amplitud,Mathf.Sin(angulo)*andar,21,dt);
            onda=oscilacion;
        }
        float seno=dt>0?amplitud:Mathf.Sin(angulo)*andar;
        float respirar=Mathf.Sin(t*(grande?1.8f:2.52f));
        float tic=Mathf.Pow(Mathf.Max(0,Mathf.Cos(t*1.68f)),10);
        float convulsion=tic*Mathf.Sin(18*t);
        float impulso=acecho*(1-carga);
        // El centro de masa cae al cambiar de apoyo y sube al pasar sobre el pie fijo.
        Vector3 pelvis=new Vector3(balance*(grande?.046f:.032f),0,0);
        float minimo=Mathf.Max(pies[0].BajadaNecesaria(pelvis),pies[1].BajadaNecesaria(pelvis));
        float altura=.025f+andar*.026f+onda*onda*.024f+dolor*.121f+carga*.091f+impulso*.026f;
        float necesaria=Mathf.Max(minimo,altura);
        flexion=dt<=0?necesaria:Mathf.Max(minimo,Suavizar(flexion,necesaria,16,dt));
        pelvis.y=-Mathf.Min(flexion,.28f);
        foreach(var pie in pies)pie.Resolver(pelvis);
        float torsion=-onda*(grande?7:5)+virar*11;
        torso.localPosition=new Vector3(pelvis.x,1.13f+pelvis.y+respirar*.013f,-.025f*carga);
        torso.localRotation=Quaternion.Euler(respirar*1.26f+impulso*8+dolor*14+carga*4,
            torsion,-balance*(grande?3.3f:2.1f)-virar*6);
        // La cabeza apunta hacia la curva antes que los hombros.
        cara.localRotation=baseCara*Quaternion.Euler(-respirar*2.6f+acecho*6+dolor*19+tic*5,
            (1-acecho)*Mathf.Sin(t*.92f)*12+convulsion*3+virar*17-torsion*.42f,
            (grande?4:10)*respirar-(grande?12:23)*tic-acecho*9+virar*4);
        if(mandibula) mandibula.localRotation=Quaternion.Euler(
            4+acecho*(grande?25:35)+respirar*3+tic*10+convulsion*2,0,convulsion*3);
        for(int i=0;i<2;i++)
        {
            float lado=i*2-1;
            float barrido=lado*(onda*.96f+seno*.28f);
            float atraso=lado*(onda*.71f+seno*.70f);
            float extender=impulso*(i==0?32:16);
            brazos[i].localRotation=Quaternion.Euler(barrido*(grande?17:14)-extender+respirar*2+carga*10,
                virar*4,lado*(1+acecho*6)+virar*5);
            codos[i].localRotation=Quaternion.Euler(-4+atraso*8-acecho*13-dolor*14,
                lado*respirar*3,lado*andar*3);
            manos[i].localRotation=Quaternion.Euler(7*respirar+acecho*14+atraso*9,6*balance-virar*10,lado*6*tic);
            faldones[i].localRotation=Quaternion.Euler(-Mathf.Max(0,-atraso)*17+andar*6+respirar*2,
                -torsion*.66f,lado*andar*3+virar*8);
        }
    }
}
