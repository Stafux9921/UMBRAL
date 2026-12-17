using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using TMPro;
using UnityEngine.UI;

// La misma curva de movimiento se muestrea en tiempo real y en el rodaje del tráiler.
public sealed class DespertarEnClase : MonoBehaviour
{
    public const float Duracion = 11.5f;
    public Transform silla;
    public AudioClip despertar;
    public Material parpado;
    public Light ventana;
    public bool Activo { get; private set; }

    PrologoUmbral juego;
    Camera camara;
    Vector3 asiento;
    DepthOfField enfoque;
    Vignette vineta;
    CanvasGroup hud;
    Material mascara;
    TextMeshProUGUI frase;
    GameObject capa;
    float tiempo, luzBase;
    AudioSource respiracion;

    public void Iniciar(PrologoUmbral prologo)
    {
        juego = prologo;
        Activo = juego.jugador.Bloqueado = true;
        camara = juego.jugador.camaraJugador.GetComponent<Camera>();
        asiento = silla.localPosition;
        luzBase = ventana.intensity;
        var perfil = juego.volumen.profile;
        if (!perfil.TryGet(out enfoque)) enfoque = perfil.Add<DepthOfField>();
        enfoque.mode.Override(DepthOfFieldMode.Gaussian);
        enfoque.gaussianMaxRadius.Override(1.45f);
        enfoque.gaussianStart.Override(.12f);
        enfoque.gaussianEnd.Override(.5f);
        perfil.TryGet(out vineta);
        hud = juego.hud.Raiz.gameObject.AddComponent<CanvasGroup>();
        hud.alpha = 0;
        capa = new GameObject("Abrir los ojos",typeof(Canvas),typeof(CanvasScaler));
        var canvas = capa.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var escala = capa.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920,1080);
        var vista = new GameObject("Párpados",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
        Ajustar(vista.rectTransform,0,1);
        vista.material = mascara = new Material(parpado);
        vista.raycastTarget = false;
        frase = new GameObject("Voz interior",typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        Ajustar(frase.rectTransform,.07f,.19f);
        frase.font = juego.hud.fuente;
        frase.fontSize = 36;
        frase.alignment = TextAlignmentOptions.Center;
        frase.fontStyle = FontStyles.Italic;
        frase.color = new Color(.96f,.9f,.79f);
        respiracion = gameObject.AddComponent<AudioSource>();
        respiracion.clip = despertar;
        respiracion.Play();
        juego.ambiente.volume = .07f;
        Muestrear(0);
    }

    void Ajustar(RectTransform rt,float min,float max)
    {
        rt.SetParent(capa.transform,false);
        rt.anchorMin = new Vector2(0,min);
        rt.anchorMax = new Vector2(1,max);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    void Update()
    {
        if (!Activo) return;
        tiempo += Time.unscaledDeltaTime;
        if (tiempo >= Duracion || (tiempo > .45f && Keyboard.current?.spaceKey.wasPressedThisFrame == true))
        {
            Muestrear(Duracion);
            Activo = juego.jugador.Bloqueado = false;
            juego.jugador.FijarInclinacion(36);
            juego.ambiente.volume = .38f;
            respiracion.Stop();
            capa.SetActive(false);
            hud.alpha = 1;
            return;
        }
        Muestrear(tiempo);
    }

    static float S(float a,float b,float t) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
    public static float Abrir(float t) => .35f*S(.55f,1.68f,t)-.35f*S(1.78f,2.15f,t)
          +.87f*S(2.42f,4.05f,t)-.87f*S(4.56f,4.81f,t)+S(4.96f,5.6f,t)
          -.95f*S(8.05f,8.23f,t)+.95f*S(8.26f,8.6f,t);

    public void Muestrear(float t)
    {
        float alzar = S(1.35f,5.9f,t), mirar = S(5.5f,7.7f,t), dePie = S(8.45f,10.95f,t);
        float fin = S(9.7f,Duracion,t), pulso = Mathf.Sin(t*2.8f)*(1-fin);
        float ojos = Abrir(t);
        float y = .899f + .326f*alzar + .385f*dePie + .012f*pulso;
        var cabeza = camara.transform;
        cabeza.localPosition = new Vector3(.043f*(1-alzar),y,.35f*(1-alzar)+.26f*(1-dePie));
        float pitch = Mathf.Lerp(11,27,alzar) - 25*mirar + 11*S(8.15f,9,t);
        cabeza.localRotation = Quaternion.Euler(Mathf.Lerp(pitch,36,fin)+pulso,
            -7*(1-alzar)+11*mirar*(1-fin),-37*(1-alzar)+pulso*1.35f-3*mirar*(1-fin));
        camara.fieldOfView = 57 + 7*alzar + 6*dePie;
        silla.localPosition = asiento + Vector3.right*(.64f*S(8.38f,9.56f,t));
        silla.localRotation = Quaternion.Euler(0,12*S(8.51f,9.86f,t),0);
        enfoque.active = t < 8.66f;
        enfoque.gaussianStart.value = .08f + 8*S(3.3f,6.6f,t)*ojos;
        enfoque.gaussianEnd.value = enfoque.gaussianStart.value + .36f + 9*S(3,7,t);
        ventana.intensity = luzBase*(.42f+.58f*S(2,6,t))*(1-.82f*(S(7.88f,8.1f,t)-S(8.36f,8.54f,t)));
        vineta.intensity.value = .29f + .36f*(1-ojos);
        mascara.SetFloat("_Apertura",ojos);
        frase.text = t<5.15f ? "¿Me quedé dormido en clase?" : "Estaban todos aquí. ¿Dónde se fueron?";
        frase.alpha = S(2.15f,2.85f,t)-S(4.52f,5.1f,t)+S(5.6f,6.3f,t)-S(8.9f,9.65f,t);
        juego.ambiente.volume = .07f+.31f*S(4,11,t);
        hud.alpha = fin;
    }
    void OnDestroy()
    {
        if (mascara) Destroy(mascara);
        if (capa) Destroy(capa);
    }
}
