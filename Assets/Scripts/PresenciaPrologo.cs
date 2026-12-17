using UnityEngine;

public sealed class PresenciaPrologo : MonoBehaviour
{
    public Vector3[] ruta;
    public float paso = 1.5f;
    public float alcance = 8f;
    public Transform cuerpo;
    public AudioSource pisadas;
    public AudioClip grito;
    AudioSource garganta;
    float contraerHasta, proximoGrito;
    float rapidez, aceleracion, velocidadAngular;

    public bool Alerta => sospecha >= .75f;
    Vector3 origen, objetivoEco, ultimaPosicion;
    Quaternion orientacion;
    int punto, sentido;
    float sospecha, pausa, distraidaHasta, aturdidaHasta;
    public GestoPresencia Gesto { get; private set; }

    void LateUpdate() => Gesto?.Avanzar(Alerta, Time.time < aturdidaHasta, Alerta && Time.time < contraerHasta);

    void OnDestroy() => Gesto?.Liberar();

    void Awake()
    {
        Gesto = new GestoPresencia(cuerpo,pisadas);
        garganta = gameObject.AddComponent<AudioSource>();
        garganta.spatialBlend=.86f;
        garganta.minDistance=2.7f; garganta.maxDistance=14;
        garganta.dopplerLevel=.25f;
        garganta.rolloffMode=AudioRolloffMode.Linear;
        garganta.volume=.68f;
        origen = transform.position;
        orientacion = transform.rotation;
        ultimaPosicion = origen;
    }

    public void Reiniciar(int semilla)
    {
        transform.SetPositionAndRotation(origen, orientacion);
        sospecha = 0;
        pausa = Time.time + 1;
        distraidaHasta = aturdidaHasta = contraerHasta = proximoGrito = 0;
        garganta.Stop();
        rapidez = aceleracion = velocidadAngular = 0;
        Gesto.Reiniciar();
        punto = 0;
        sentido = (semilla & 1) == 0 ? 1 : -1;
    }

    public void Distraer(Vector3 lugar, float duracion)
    {
        objetivoEco = lugar;
        distraidaHasta = Time.time + duracion;
        sospecha = 0;
    }

    public void Desorientar(float duracion)
    {
        aturdidaHasta = Time.time + duracion;
        sospecha = 0;
    }

    public float Vigilar(JugadorPrimeraPersona jugador, bool aSalvo, bool oculto)
    {
        float tiempo = Time.time;
        float dt = Time.deltaTime;
        if (dt <= 0 || ruta == null || ruta.Length == 0) return 0;
        if (tiempo < aturdidaHasta)
        {
            velocidadAngular = 0;
            Avanzar(0, .055f, dt);
            return 0;
        }
        Vector3 hacia = jugador.transform.position - transform.position;
        float distancia = hacia.magnitude;
        Vector3 ojos = transform.position + Vector3.up * 1.65f;
        Vector3 blanco = jugador.camaraJugador.position;
        bool despejado = !Physics.Linecast(ojos, blanco, out RaycastHit golpe,
                            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ||
                         golpe.transform.IsChildOf(jugador.transform);
        bool mirando = Vector3.Dot(transform.forward, hacia.normalized) > .52f || distancia < 1.4f;
        float vision = alcance * (oculto ? .34f : jugador.EnSigilo ? .58f : 1f);
        bool distraida = tiempo < distraidaHasta;
        bool detecta = !aSalvo && !distraida && ((despejado && mirando && distancia < vision) ||
                       distancia < jugador.Ruido * (despejado ? 5f : 2f) * (oculto ? .45f : 1f));
        bool enPersecucion = Alerta;
        sospecha = Mathf.Clamp01(sospecha + (detecta ? 1.9f : -.48f) * dt);
        if(!enPersecucion && Alerta && tiempo>=proximoGrito)
        {
            // Se queda clavada mirando un instante antes de abalanzarse.
            contraerHasta=tiempo+.47f;
            proximoGrito=tiempo+8;
            if(grito) garganta.PlayOneShot(grito);
        }
        if (detecta) ultimaPosicion = jugador.transform.position;

        // Si al recuperarse aún ve al jugador, espera a confirmar la detección
        // mirándolo. Así evita un amago en dirección contraria hacia la patrulla.
        bool atendiendo = detecta && !Alerta;
        Vector3 destino = distraida ? objetivoEco : (Alerta && !aSalvo) || atendiendo ? ultimaPosicion : ruta[punto];
        Vector3 desplazamiento = Vector3.ProjectOnPlane(destino - transform.position, Vector3.up);
        bool patrulla = !distraida && !Alerta && !atendiendo;
        if (patrulla && desplazamiento.sqrMagnitude < .12f && tiempo >= pausa)
        {
            punto = (punto + sentido + ruta.Length) % ruta.Length;
            pausa = tiempo + .7f;
            desplazamiento = Vector3.ProjectOnPlane(ruta[punto] - transform.position, Vector3.up);
        }

        float metros = desplazamiento.magnitude;
        float objetivo = 0;
        bool cargar = Alerta && tiempo < contraerHasta;
        if (metros > .1f)
        {
            // Los hombros anticipan el viraje. Frenar antes de girar evita correr de costado.
            float rumbo = Mathf.Atan2(desplazamiento.x,desplazamiento.z) * Mathf.Rad2Deg;
            float actual = transform.eulerAngles.y;
            float giro = Mathf.SmoothDampAngle(actual,rumbo,ref velocidadAngular,
                Alerta ? .117f : .165f, Alerta ? 344 : 215, dt);
            transform.rotation = Quaternion.Euler(0,giro,0);
            if ((!patrulla || tiempo >= pausa) && !cargar && !atendiendo)
            {
                float alineacion = Mathf.Clamp01(Vector3.Dot(transform.forward,desplazamiento/metros));
                float impulso = Alerta ? Mathf.Lerp(1.94f,1.48f,Mathf.SmoothStep(0,1,
                    Mathf.InverseLerp(.43f,.92f,tiempo-contraerHasta))) : 1f;
                float frenado = Mathf.Sqrt(2 * (Alerta ? 9 : 3.4f) * Mathf.Max(0,metros-.1f));
                objetivo = Mathf.Min(paso*impulso,frenado) * Mathf.SmoothStep(0,1,alineacion);
            }
        }
        else velocidadAngular = 0;
        Avanzar(objetivo, cargar ? .062f : Alerta ? .109f : .177f, dt);

        return !aSalvo && despejado && Alerta && distancia < 2.65f ? (distancia < 1.1f ? 38f : 15f) * dt : 0;
    }
    // Integramos la rapidez en la dirección del cuerpo y limitamos el desplazamiento
    // con la distancia libre. La inercia no puede atravesar al jugador ni los muros.
    void Avanzar(float objetivo, float suavidad, float dt)
    {
        const float margen=.075f;
        Vector3 direccion=transform.forward;
        float libre=float.PositiveInfinity;
        if(objetivo>0 || rapidez>0)
        {
            float ver=Mathf.Max(.6f,rapidez*dt+.25f);
            if(Physics.SphereCast(transform.position+Vector3.up*.72f,.28f,direccion,
                out RaycastHit golpe,ver+margen,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            {
                libre=Mathf.Max(0,golpe.distance-margen);
                objetivo=Mathf.Min(objetivo,libre*4.75f);
            }
        }
        float antes = rapidez;
        rapidez = Mathf.SmoothDamp(rapidez,objetivo,ref aceleracion,suavidad,Mathf.Infinity,dt);
        if (rapidez < .004f && objetivo == 0) rapidez = aceleracion = 0;
        float avance = (antes + rapidez) * .5f * dt;
        if (avance <= 0) return;
        if(avance>libre)
        {
            avance=libre;
            rapidez=aceleracion=0;
        }
        transform.position += direccion*avance;
    }
}
