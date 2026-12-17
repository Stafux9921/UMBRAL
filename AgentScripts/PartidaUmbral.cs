using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
using System.Reflection;

public static class PartidaUmbral
{
    public static Task<string> Ensayo()=>Rodar(960,8);
    public static Task<string> Grabar()=>Rodar(1920,24);

    static async Task<string> Rodar(int w,int fps)
    {
        var d=Object.FindAnyObjectByType<PrologoUmbral>();
        if(!Application.isPlaying||!d||d.Despertando) throw new System.Exception("Espera a estar de pie en el aula.");
        var j=d.jugador;
        var c=j.camaraJugador.GetComponent<Camera>();
        var teclado=InputSystem.AddDevice<Keyboard>();
        var entrada=new KeyboardState();
        void Inyectar()
        {
            if(InputState.currentUpdateType!=InputUpdateType.Dynamic) return;
            InputState.Change(teclado,entrada);
            teclado.MakeCurrent();
        }
        InputSystem.onAfterUpdate+=Inyectar;
        var canvas=d.hud.Raiz.GetComponent<Canvas>();
        var escalador=canvas.GetComponent<CanvasScaler>();
        var original=c.targetTexture;
        var anterior=Time.captureDeltaTime;
        int h=w*9/16;
        var rt=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);
        var mundo=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);
        var fondo=new GameObject("Fondo de cámara",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
        fondo.texture=mundo;
        fondo.transform.SetParent(canvas.transform,false);
        fondo.transform.SetAsFirstSibling();
        fondo.rectTransform.anchorMin=Vector2.zero;fondo.rectTransform.anchorMax=Vector2.one;
        fondo.rectTransform.offsetMin=fondo.rectTransform.offsetMax=Vector2.zero;
        fondo.raycastTarget=false;
        var pix=new Texture2D(w,h,TextureFormat.RGB24,false);
        var overlay=new GameObject("Rodaje · visor").AddComponent<Camera>();
        var dir=Path.GetFullPath("Recordings/"+(w==960?"Ensayo":"Partida"));
        Directory.CreateDirectory(dir);
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        object Leer(string clave)=>typeof(PrologoUmbral).GetField(clave,flags).GetValue(d);
        var activas=(bool[])Leer("desbloqueada");
        var marca=new GameObject("Punto de corte").transform;
        void Guardar(string archivo)
        {
            var anteriorRT=RenderTexture.active;
            RenderTexture.active=rt;
            pix.ReadPixels(new Rect(0,0,w,h),0,0,false);
            RenderTexture.active=anteriorRT;
            File.WriteAllBytes(Path.Combine(dir,archivo+".jpg"),pix.EncodeToJPG(94));
        }
        void Entrada(params Key[] keys)=>entrada=new KeyboardState(keys);
        void Ir(float x,float z,Vector3 vista)
        {
            marca.position=new Vector3(x,.05f,z);
            marca.rotation=Quaternion.identity;
            j.VolverA(marca);
            j.ApuntarHacia(vista,3000);
        }
        try
        {
            c.targetTexture=mundo;c.aspect=16f/9;
            overlay.transform.position=new Vector3(0,2400,0);
            overlay.orthographic=true;
            overlay.clearFlags=CameraClearFlags.SolidColor;
            overlay.cullingMask=1<<5;
            overlay.allowHDR=false;overlay.allowMSAA=false;
            overlay.targetTexture=rt;
            overlay.depth=c.depth+5;
            overlay.GetUniversalAdditionalCameraData().renderPostProcessing=false;
            overlay.GetUniversalAdditionalCameraData().renderShadows=false;
            canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=overlay;
            canvas.planeDistance=2;
            escalador.enabled=false;
            canvas.scaleFactor=w/1920f;
            foreach(var r in d.hud.Raiz.GetComponentsInChildren<Transform>(true))r.gameObject.layer=5;
            Time.captureFramerate=fps;
            for(int n=0;n<4;n++)await Awaitable.NextFrameAsync();
            var v=d.presencias[0];var i=d.presencias[1];
            var bitacora=new System.Text.StringBuilder();
            void Sombra(PresenciaPrologo sombra,float x,float z,float angulo)
            {
                sombra.Reiniciar(2);
                sombra.transform.SetPositionAndRotation(new Vector3(x,0,z),Quaternion.Euler(0,angulo,0));
            }
            bool muere=false;
            // Cada corte coloca a los actores en el inicio del plano.
            // La IA, los costes, el daño, las interacciones y el HUD siguen en Play.
            int total=122*fps;
            for(int n=0;n<total;n++)
            {
                if(!Application.isPlaying||!d)throw new System.Exception("La escena se ha detenido.");
                float t=n/(float)fps;
                bool En(float a,float b)=>n>=Mathf.RoundToInt(a*fps)&&n<Mathf.RoundToInt(b*fps);
                bool Entra(float a)=>n==Mathf.RoundToInt(a*fps);
                float S(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
                void Mirar(Vector3 destino,float rapidez=7)=>j.ApuntarHacia(destino,rapidez);
                void Pulsa(float punto, Key k){if(Entra(punto)) Entrada(k);}
                void Tomar(ObjetoInteractuable objeto,float inicio,float fin,float cerca,float lado=0)
                {
                    if(!En(inicio,fin))return;
                    Vector3 destino=objeto.transform.position;
                    if(Entra(inicio)) Ir(destino.x+lado,destino.z-cerca,destino+Vector3.up*.68f);
                    Mirar(destino+Vector3.up*(.68f*(1-S(inicio,inicio+.83f))),18);
                    Pulsa(inicio+1.25f,Key.E);
                    Pulsa(fin-.26f,Key.Space);
                }
                Entrada();
                if(t<3)Mirar(d.fragmentos[0].transform.position+Vector3.up*(.27f-.26f*S(.2f,2.1f)),5);
                Pulsa(3,Key.E); Pulsa(7.75f,Key.Space);
                if(En(7.75f,10.5f))Mirar(new(-11,1.95f,9.7f),2.3f);
                if(Entra(10.5f)) Ir(0,5.95f,new(.4f,1.5f,16));
                if(En(10.5f,16))
                {
                    Mirar(new(-.25f+.4f*Mathf.Sin(t*1.85f),1.61f,19f),4);
                    if(t<12.1f) Entrada(Key.W);
                    else if(t<14.5f) Entrada(Key.W,Key.LeftCtrl);
                    else if(t<15.5f) Entrada(Key.W);
                }
                if(Entra(16))Ir(-12.8f,19.05f,new(-15,1.75f,24));
                if(En(16,20))
                {
                    Vector3 punto=d.fragmentos[1].transform.position;
                    Mirar(Vector3.Lerp(new(-15,1.75f,24),punto,S(17,19)),8);
                    if(En(17.75f,18.12f))Entrada(Key.W);
                }
                Pulsa(16.55f,Key.Digit1);
                Pulsa(19.75f,Key.E);Pulsa(22.74f,Key.Space);
                Tomar(d.fragmentos[2],23,26.5f,1.21f,.43f);
                Tomar(d.fragmentos[3],26.5f,30,1.17f,-.21f);
                Tomar(d.fragmentos[4],30,33.5f,1.3f,-.27f);
                Tomar(d.fragmentos[5],33.5f,37,1.23f,.19f);

                if(Entra(37))
                {
                    Ir(-.37f,18.45f,new(-2.66f,1.83f,23));
                    Sombra(v,-2.42f,23,160);
                }
                if(En(37,42))
                {
                    Mirar(v.transform.position+Vector3.up*1.66f);
                    if(En(37.9f,40.6f)) Entrada(Key.D,Key.LeftCtrl);
                }
                Pulsa(37.15f,Key.Digit2);
                if(Entra(42))
                {
                    Ir(.13f,18.52f,new(-1.4f,1.58f,24));
                    Sombra(v,-1.54f,24,193);
                }
                if(En(42,47.25f))
                {
                    Vector3 ruido=new(5.7f,.68f,24);
                    float mira=S(42,42.62f)-S(43.35f,44.25f);
                    Mirar(Vector3.Lerp(v.transform.position+Vector3.up*1.75f,ruido,mira),11);
                    if(t>44.3f) Entrada(Key.W,Key.LeftCtrl);
                }
                Pulsa(43,Key.Digit4);
                if(Entra(47.25f))Ir(.53f,5,new(0,1.5f,17));
                if(En(47.25f,51.25f))
                {
                    Mirar(new(.1f,1.35f+.28f*S(48.3f,49.5f),19));
                    if(En(47.5f,48.33f)||En(49,50.24f)) Entrada(Key.W);
                }
                Pulsa(48.55f,Key.Digit5);
                if(Entra(51.25f))
                {
                    Ir(.3f,19.75f,new(-.25f,1.84f,24.22f));
                    Sombra(v,-.27f,24.02f,171);
                }
                if(En(51.25f,56.25f))
                {
                    Mirar(v.transform.position+Vector3.up*1.8f);
                    if(En(53.3f,55.6f))Entrada(Key.D,Key.LeftCtrl);
                }
                Pulsa(52.75f,Key.Digit6);
                if(Entra(56.25f))Ir(-12.8f,23,new(-16,1.65f,27));
                if(En(56.25f,62)) Mirar(new(-16,1.76f,26.7f-5.3f*S(57,61.86f)),3);
                Pulsa(56.85f,Key.Digit3);
                if(Entra(62))
                {
                    Ir(-.21f,34.1f,new(.22f,1.83f,40.2f));
                    Sombra(i,.24f,40.16f,181);
                }
                if(En(62,70.5f)&&!d.hud.JuegoTerminado)
                {
                    float metros=Vector3.Distance(j.transform.position,i.transform.position);
                    Mirar(i.transform.position+Vector3.up*Mathf.Lerp(2.45f,1.76f,Mathf.InverseLerp(.9f,4,metros)),11);
                    if(En(63.15f,64))Entrada(Key.S,Key.LeftCtrl);
                }
                if(d.hud.JuegoTerminado&&!muere){muere=true;bitacora.AppendLine("QUIEBRE "+t);}
                Pulsa(70,Key.R);
                if(En(70.5f,73.5f))
                {
                    Mirar(new(.34f,1.55f,42),3);
                    if(En(70.75f,73.4f))Entrada(Key.W,Key.LeftShift);
                }
                Tomar(d.recuerdo,73.5f,79.5f,1.35f,-.55f);
                if(En(79.5f,82.5f))Mirar(d.mesaFusion.transform.position+Vector3.up*.28f*Mathf.Sin((t-79.5f)*1.07f),5);
                Pulsa(82.5f,Key.E);
                Pulsa(85,Key.Digit1);Pulsa(87.5f,Key.Digit2);Pulsa(90.25f,Key.Enter);
                Pulsa(92.5f,Key.E); Pulsa(93.25f,Key.Digit5);Pulsa(94.25f,Key.Digit6);Pulsa(96,Key.Enter);
                Pulsa(98,Key.E);Pulsa(98.75f,Key.Digit3);Pulsa(99.75f,Key.Digit4);Pulsa(101.5f,Key.Enter);
                if(Entra(104))
                {
                    // Mantener distancia cuando la patrulla dobla hacia el patio.
                    Ir(-.69f,31.05f,new(.6f,1.7f,39.3f));
                    Sombra(i,.74f,39.14f,185);
                }
                if(En(104,109))
                {
                    Mirar(i.transform.position+Vector3.up*1.75f);
                    if(En(105.1f,106.4f)) Entrada(Key.A,Key.LeftCtrl);
                }
                Pulsa(104.17f,Key.Digit7);
                if(Entra(109))
                {
                    Ir(.83f,35.65f,new(.68f,1.51f,44.5f));
                    Sombra(i,-.65f,39.87f,172);
                }
                if(En(109,113.5f))
                {
                    Mirar(Vector3.Lerp(new(.68f,1.51f,44.5f),i.transform.position+Vector3.up*1.71f,S(110.42f,111.67f)));
                    if(En(110.96f,111.37f))Entrada(Key.S);
                }
                Pulsa(110.25f,Key.Digit8);
                if(Entra(113.5f))
                {
                    Ir(.21f,45.51f,new(-.45f,1.4f,53));
                    Sombra(i,.9f,34,180);
                }
                if(En(113.5f,122f))
                {
                    Mirar(new(.06f+.16f*Mathf.Sin(t*2.2f),1.57f+1.12f*S(115,119),58.5f));
                    if(En(114.75f,118.3f))Entrada(Key.W);
                }
                Pulsa(114,Key.Digit9);
                await Awaitable.NextFrameAsync();
                if(Entra(82.5f)||Entra(92.5f)||Entra(98))
                    foreach(var r in d.hud.Raiz.GetComponentsInChildren<Transform>(true))r.gameObject.layer=5;
                if(n%fps==0)
                {
                    bitacora.AppendLine($"{t,3} {j.transform.position} {Mathf.RoundToInt(d.cordura.corduraActual),3} {string.Concat(activas.Select(b=>b?'1':'-'))} " +
                        $"{(d.hud.JuegoTerminado?"X":(bool)Leer("enMemoria")?"M":(bool)Leer("fusionando")?"F":"-")}  v{v.transform.position}  i{i.transform.position}  {j.Ruido}");
                    File.WriteAllText(Path.Combine(dir,"partida.txt"),bitacora.ToString());
                }
                Guardar(n.ToString("D4"));
            }
            return $"Se recogieron {activas.Count(b=>b)}/9 habilidades. Muerte: {muere}. Reja abierta: {!d.pasoEscalera.activeSelf}.";
        }
        finally
        {
            InputSystem.onAfterUpdate-=Inyectar;
            InputSystem.RemoveDevice(teclado);
            Time.captureDeltaTime=anterior;
            c.targetTexture=original;c.ResetAspect();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.worldCamera=null;
            escalador.enabled=true;
            overlay.targetTexture=null;
            Object.Destroy(overlay.gameObject);
            Object.Destroy(marca.gameObject);
            Object.Destroy(fondo.gameObject);mundo.Release();Object.Destroy(mundo);Object.Destroy(pix);rt.Release();Object.Destroy(rt);
        }
    }
}
