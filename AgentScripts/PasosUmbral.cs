using UnityEngine;
using System.IO;
using System.Threading.Tasks;
using System.Globalization;

// Sesión de cámara dentro de Play Mode. Sólo cambia la copia temporal del nivel.
// La IA obtiene las mismas rutas y estímulos al repetir una toma.
public static class PasosUmbral
{
    public static Task<string> Antes()=>Grabar("Anterior",60);
    public static Task<string> Despues()=>Grabar("Actual",60);
    public static Task<string> Prueba()=>Grabar("PasoPrueba",15);

    static async Task<string> Grabar(string nombre,int fps)
    {
        var d=Object.FindAnyObjectByType<PrologoUmbral>();
        if(!Application.isPlaying||!d||d.Despertando)throw new System.Exception("Espera al final del despertar.");
        d.enabled=false; d.jugador.enabled=false;
        d.hud.Raiz.gameObject.SetActive(false);
        foreach(var luz in Object.FindObjectsByType<LuzParpadeante>()) luz.enabled=false;
        var cam=d.jugador.camaraJugador.GetComponent<Camera>();
        var jugador=d.jugador.transform;
        var marca=new GameObject("Inicio de toma").transform;
        var pos=cam.transform;
        var anterior=Time.captureDeltaTime;
        var dir=Path.GetFullPath("Recordings/"+nombre);
        Directory.CreateDirectory(dir);
        var datos=new System.Text.StringBuilder("t,x,z,yaw,izqX,izqY,izqZ,derX,derY,derZ,alerta\n");
        Light Foco(Color color,float intensidad)
        {
            var f=new GameObject("Contraluz de cámara").AddComponent<Light>();
            f.type=LightType.Point; f.color=color;f.range=7; f.intensity=intensidad;
            return f;
        }
        var fria=Foco(new Color(.59f,.73f,1),4.3f);
        var roja=Foco(new Color(.96f,.16f,.09f),2.2f);
        int w=fps==60?960:480,h=w*9/8;
        var rt=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);
        var pix=new Texture2D(w,h,TextureFormat.RGB24,false);
        cam.targetTexture=rt;cam.aspect=8f/9;cam.fieldOfView=45;
        float S(float a,float b,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        PresenciaPrologo p=null;
        Transform izq=null,der=null;
        void Empezar(int quien,Vector3 origen,float yaw,Vector3 destino,Vector3 jugadorEn)
        {
            foreach(var sombra in d.presencias) sombra.gameObject.SetActive(false);
            p=d.presencias[quien];p.gameObject.SetActive(true);
            p.ruta=new[]{destino,origen}; p.Reiniciar(2);
            p.transform.SetPositionAndRotation(origen,Quaternion.Euler(0,yaw,0));
            marca.position=jugadorEn;d.jugador.VolverA(marca);
            foreach(var t in p.cuerpo.GetComponentsInChildren<Transform>())
            {
                if(t.name=="Tobillo izq")izq=t;
                if(t.name=="Tobillo der")der=t;
            }
        }
        try
        {
            Time.captureFramerate=fps;
            for(int n=0;n<4;n++)await Awaitable.NextFrameAsync();
            for(int n=0;n<20*fps;n++)
            {
                if(!Application.isPlaying || !d) throw new System.Exception("Sesión detenida");
                float t=n/(float)fps;
                if(n==0) Empezar(0,new(-3,0,23),90,new(2.5f,0,23),new(0,.05f,7));
                if(n==8*fps) Empezar(1,new(2.62f,0,25),-90,new(-3,0,25),new(0,.05f,7));
                if(n==14*fps) Empezar(0,new(.15f,0,26.7f),180,new(.1f,0,22),new(0,.05f,19.6f));
                if(n==11*fps) p.Distraer(new Vector3(3,0,22.2f),4);
                if(n==17*fps+fps/2)p.Desorientar(1.1f);
                bool caza=n>=14*fps;
                if(caza)pos.localPosition=new Vector3(0,1.58f,0);
                p.Vigilar(d.jugador,!caza,false);
                Vector3 q=p.transform.position;
                var foco=q+Vector3.up*1.26f;
                if(!caza)
                {
                    float orbita=t<8?-.45f+.78f*S(2,7,t):.33f-.96f*S(8,13,t);
                    pos.position=q+Quaternion.Euler(0,orbita*57,0)*new Vector3(0,1.02f,-4.37f);
                }
                else
                {
                    float altura=S(15.8f,17.75f,t);
                    foco+=Vector3.up*(.94f*altura);
                    pos.position=new Vector3(-.16f,1.34f,19.62f-1.54f*S(15,17,t));
                }
                pos.LookAt(foco);
                fria.transform.position=q+new Vector3(-1.54f,2.88f,-1.54f);
                roja.transform.position=q+new Vector3(1.65f,1.68f,1.62f);
                await Awaitable.NextFrameAsync();
                var tmp=RenderTexture.active;
                RenderTexture.active=rt;
                pix.ReadPixels(new Rect(0,0,w,h),0,0,false);
                RenderTexture.active=tmp;
                File.WriteAllBytes(Path.Combine(dir,n.ToString("D4")+".jpg"),pix.EncodeToJPG(94));
                datos.AppendLine(string.Format(CultureInfo.InvariantCulture,
                    "{0:F4},{1:F4},{2:F4},{3:F3},{4:F5},{5:F5},{6:F5},{7:F5},{8:F5},{9:F5},{10}",
                    t,q.x,q.z,p.transform.eulerAngles.y,izq.position.x,izq.position.y,izq.position.z,
                    der.position.x,der.position.y,der.position.z,p.Alerta?1:0));
            }
            File.WriteAllText(Path.Combine(dir,"movimiento.csv"),datos.ToString());
            return nombre+" "+20*fps+" fotogramas";
        }
        finally
        {
            Time.captureDeltaTime=anterior;
            cam.targetTexture=null;
            Object.Destroy(fria.gameObject);Object.Destroy(roja.gameObject);
            Object.Destroy(pix);rt.Release();Object.Destroy(rt);Object.Destroy(marca.gameObject);
        }
    }
}
