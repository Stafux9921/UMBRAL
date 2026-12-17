using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Threading.Tasks;
using System.IO;

// Ejecutar durante una partida nueva con unity command script run.
// El rodaje sólo modifica la copia en Play Mode. Detener Play al terminar.
public static class RodajeUmbral
{
    public static Task<string> Prueba() => Rodar(true);
    public static Task<string> Trailer() => Rodar(false);
    static readonly int[] Muestras = {32,81,136,178,225,260,310,375,426,482,528,568,608,649,700,767,808,813,862};

    static async Task<string> Rodar(bool maqueta)
    {
        var d=Object.FindAnyObjectByType<PrologoUmbral>();
        if(!Application.isPlaying || !d) throw new System.InvalidOperationException("Abre el prólogo en Play.");
        var inicio=d.GetComponent<DespertarEnClase>();
        var cam=Camera.main;
        var espejo=cam.GetComponent<ReflejoUmbral>();
        var g=d.presencias[0];
        var i=d.presencias[1];
        d.enabled=false;
        d.jugador.enabled=false;
        d.jugador.Bloqueado=true;
        d.jugador.transform.rotation=Quaternion.Euler(0,-90,0);
        d.jugador.GetComponent<CharacterController>().enabled=false;
        d.jugador.transform.position=new(-4.65f,.055f,9);
        d.hud.Raiz.gameObject.SetActive(false);
        d.pasoHall.SetActive(false);
        d.fragmentos[0].gameObject.SetActive(true);
        foreach(var source in Object.FindObjectsByType<AudioSource>()) source.Stop();
        foreach(var c in Object.FindObjectsByType<Canvas>()) c.enabled=false;
        foreach(var luz in Object.FindObjectsByType<LuzParpadeante>()) luz.enabled=false;
        inicio.enabled=false;
        g.enabled=i.enabled=false;
        var particulas=Object.FindObjectsByType<ParticleSystem>();
        foreach(var polvo in particulas) { polvo.Pause(); }
        int w=maqueta?960:1920, h=w*9/16;
        string dir=Path.GetFullPath(maqueta?"Recordings/Muestras":"Recordings/Umbral");
        Directory.CreateDirectory(dir);
        var original=cam.targetTexture;
        var rt=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);
        var pixels=new Texture2D(w,h,TextureFormat.RGB24,false);
        var mascara=new Material(inicio.parpado);
        var activa=RenderTexture.active;
        Light Nuevo(string nombre, Color color, float rango)
        {
            var luz=new GameObject(nombre).AddComponent<Light>();
            luz.type=LightType.Point;luz.color=color;luz.range=rango;return luz;
        }
        var perfil=Nuevo("Rodaje · luz lateral",new(.67f,.82f,1),6);
        var contra=Nuevo("Rodaje · contraluz",new(.74f,.82f,1),6);
        var rio=Nuevo("Rodaje · luz de alarma",new(1,.21f,.088f),6);
        var vol=d.volumen.profile;
        vol.TryGet(out DepthOfField foco);
        vol.TryGet(out Vignette vineta);
        void Posicion(Vector3 origen,Vector3 destino,float fov,float roll=0)
        {
            cam.transform.SetPositionAndRotation(origen,Quaternion.LookRotation(destino-origen)*Quaternion.Euler(0,0,roll));
            cam.fieldOfView=fov;
        }
        void Iluminar(Vector3 lado,float fuerza,Vector3 fondo,float intensidad)
        {
            perfil.transform.position=lado;perfil.intensity=fuerza;
            contra.transform.position=fondo;contra.intensity=intensidad;
        }
        void Alarma(Vector3 posicion,float intensidad)
        {
            rio.transform.position=posicion;rio.intensity=intensidad;
        }
        float S(float x)=>Mathf.SmoothStep(0,1,x);
        float Sin(float ang)=>Mathf.Sin(ang);
        try
        {
            cam.targetTexture=rt;cam.aspect=16f/9;
            for(int n=0;n<(maqueta?Muestras.Length:960);n++)
            {
                if(!Application.isPlaying || !cam) return "Rodaje interrumpido";
                int fotograma=maqueta?Muestras[n]:n;
                float t=fotograma/24f;
                float pulso=Sin(t*2.5f);
                g.transform.SetPositionAndRotation(new(-3.3f,0,25),Quaternion.Euler(0,180,0));
                i.transform.SetPositionAndRotation(new(.62f,0,40.1f),Quaternion.Euler(0,188,0));
                g.Gesto.Posar(t,0,0,0); i.Gesto.Posar(t,0,0,0);
                rio.intensity=perfil.intensity=contra.intensity=0;
                d.pasoEscalera.SetActive(t<26);
                foco.active=false;
                vineta.intensity.value=.31f;
                foreach(var ps in particulas) ps.Simulate(maqueta?.32f:1f/24,true,false,false);
                if(t<10)
                {
                    inicio.Muestrear(t);
                    Iluminar(new(-8.27f,2.16f,10.52f),1.5f,new(-5,2.1f,6.12f),1.56f);
                }
                else if(t<11.75f)
                {
                    float a=(t-10)/1.75f;
                    Posicion(new(-5.2f-.144f*a,1.27f-.085f*a,9.13f-.115f*a),new(-5.66f,.83f,9),42-a*3,-5);
                    foco.active=true;foco.gaussianStart.value=.8f;foco.gaussianEnd.value=1.5f;
                }
                else if(t<14) { }
                else if(t<18)
                {
                    float a=(t-14)/4;
                    Posicion(new(.89f-.36f*a,1.46f+.02f*pulso,1.41f+6.8f*a),new(-.48f,1.46f,13+5*a),59,-2+3*a);
                    g.transform.position=new(-2.1f+3*a,0,21.86f);
                    g.Gesto.Posar(t,t*.45f,.7f,0);
                    Iluminar(new(-1.1f,2.08f,4.1f),2.4f,new(1.01f,2.23f,11.31f),2.37f);
                    Alarma(new(1.26f,1.92f,14.76f),2.6f*(.68f+.32f*Sin(t*8)));
                }
                else if(t<22.5f)
                {
                    float v=t-18,a=v/4.5f;
                    float avance=Mathf.Max(0,v-.48f)*1.05f+.29f*Mathf.Max(0,v-3.24f)*3.18f;
                    float z=27.36f-avance;
                    g.transform.SetPositionAndRotation(new(0,0,z),Quaternion.Euler(0,163+16*S(a*3),0));
                    g.Gesto.Posar(t,avance/1.72f,S(v*2),S((a-.51f)*3));
                    Posicion(new(-1.36f+1.53f*a,.64f+.73f*S(a),19.72f-.15f*a),new(.02f,1.53f+.41f*a,z),40+6*a,1.7f*Sin(a*4));
                    Iluminar(new(-2.2f,2.43f,z-1.39f),4.77f,new(1.42f,3.1f,z+1.17f),8.92f);
                    Alarma(new(3.2f,1.68f,26),2.8f);
                }
                else if(t<26)
                {
                    float a=(t-22.5f)/3.5f;
                    float z=38.41f-1.82f*S(a);
                    i.transform.SetPositionAndRotation(new(.6f,0,z),Quaternion.Euler(0,104+90*S((a-.14f)*3),0));
                    i.Gesto.Posar(t,1.82f*S(a)/1.26f,Sin(a*Mathf.PI),S(a*1.8f));
                    Posicion(new(-1.32f+.95f*a,1.46f+.14f*a,33.04f+1.92f*a),new(.57f,1.47f+.78f*S(a),z),39,-3+5*a);
                    Iluminar(new(-.63f,2.17f,z-.5f),2.14f,new(1.05f,2.44f,z+.65f),2.9f);
                    Alarma(new(-1.49f,1.7f,40.4f),1.7f);
                }
                else if(t<28.5f)
                {
                    float a=(t-26)/2.5f;
                    float z=36+4.4f*a;
                    i.transform.SetPositionAndRotation(new(-.33f,0,z),Quaternion.Euler(0,0,0));
                    i.Gesto.Posar(t,4.4f*a/1.26f,1,1);
                    Posicion(new(1.04f-.51f*a,.31f+.04f*Sin(18*t),z+2.41f),new(-.29f,.58f+.44f*a,z),47,5+2*Sin(9*t));
                    Iluminar(new(.72f,1.28f,z-1),4.71f,new(-1.28f,2.1f,z+1),1.38f);
                }
                else if(t<31)
                {
                    float a=(t-28.5f)/2.5f;
                    Posicion(new(.08f*Sin(12*t),1.52f+.08f*Sin(19*t),45.81f+8.32f*a),new(.24f,2.28f+.05f*Sin(17*t),58.6f),65+6*a,3*Sin(12*t));
                    Alarma(new(-.5f,2.33f,56.6f),3.5f+Sin(20*t));
                }
                else if(t<32 || t>=33 && t<34.5f)
                {
                    bool vigilante=t<32;
                    float a=vigilante?t-31:(t-33)/1.5f;
                    var sombra=vigilante?g:i;
                    float z=vigilante?22.5f:37.7f;
                    sombra.transform.SetPositionAndRotation(new(0,0,z),Quaternion.Euler(0,180,0));
                    sombra.Gesto.Posar(t,0,0,a);
                    float altura=vigilante?2.39f:2.33f;
                    Posicion(new(.29f*(1-a),altura-.41f+.33f*a,z-2.3f+(vigilante?.95f:1.33f)*S(a)),new(vigilante?-.066f:.01f,altura-.06f,z-.33f),35+9*a,-8+13*a);
                    Iluminar(new(-.7f,2.84f,z-.64f),.81f,new(.61f,2.52f,z+.32f),3.66f);
                    Alarma(new(.62f,2.05f,z-.43f),.49f+.27f*Sin(t*13));
                }
                else if(t>=34.5f)
                {
                    Posicion(new(.05f,1.57f,1.06f+(t-34.5f)*.19f),new(0,1.41f,15),54);
                    foco.active=true;foco.gaussianStart.value=.1f;foco.gaussianEnd.value=.52f;
                    vineta.intensity.value=.57f;
                }
                if(t>=11.75f && t<14) Graphics.Blit(d.ilustraciones[0],rt);
                else if(t>=32 && t<33) Graphics.Blit(Texture2D.blackTexture,rt);
                else
                {
                    espejo.Reflejar();
                    cam.Render();
                    if(t<10)
                    {
                        mascara.SetFloat("_Apertura",DespertarEnClase.Abrir(t));
                        Graphics.Blit(Texture2D.whiteTexture,rt,mascara);
                    }
                }
                RenderTexture.active=rt;
                pixels.ReadPixels(new Rect(0,0,w,h),0,0,false);
                RenderTexture.active=activa;
                File.WriteAllBytes(Path.Combine(dir,fotograma.ToString("D4")+".jpg"),pixels.EncodeToJPG(96));
                if(n%4==3) await Task.Yield();
            }
            return dir;
        }
        finally
        {
            RenderTexture.active=activa;
            if(cam) {cam.targetTexture=original;cam.ResetAspect();}
            rt.Release();Object.Destroy(rt);Object.Destroy(pixels);Object.Destroy(mascara);
            foreach(var l in new[]{perfil,contra,rio}) if(l)Object.Destroy(l.gameObject);
        }
    }
}
