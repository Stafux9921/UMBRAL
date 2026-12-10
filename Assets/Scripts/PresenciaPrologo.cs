using UnityEngine;

public sealed class PresenciaPrologo : MonoBehaviour
{
    public Vector3[] ruta;
    public float paso = 1.5f;
    public float alcance = 8f;
    public Transform cuerpo;
    public AudioSource pisadas;

    public bool Alerta => sospecha >= .75f;
    Vector3 origen, objetivoEco, ultimaPosicion;
    Quaternion orientacion;
    int punto, sentido;
    float sospecha, pausa, distraidaHasta, aturdidaHasta, siguientePaso;

    void Awake()
    {
        origen = transform.position;
        orientacion = transform.rotation;
        ultimaPosicion = origen;
    }

    public void Reiniciar(int semilla)
    {
        transform.SetPositionAndRotation(origen, orientacion);
        sospecha = 0;
        pausa = Time.time + 1;
        distraidaHasta = aturdidaHasta = 0;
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
        if (tiempo < aturdidaHasta || ruta.Length == 0) return 0;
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
        sospecha = Mathf.Clamp01(sospecha + (detecta ? 1.9f : -.48f) * dt);
        if (detecta) ultimaPosicion = jugador.transform.position;

        Vector3 destino = distraida ? objetivoEco : Alerta && !aSalvo ? ultimaPosicion : ruta[punto];
        Vector3 desplazamiento = Vector3.ProjectOnPlane(destino - transform.position, Vector3.up);
        bool patrulla = !distraida && !Alerta;
        if (patrulla && desplazamiento.sqrMagnitude < .12f && tiempo >= pausa)
        {
            punto = (punto + sentido + ruta.Length) % ruta.Length;
            pausa = tiempo + .7f;
            desplazamiento = Vector3.ProjectOnPlane(ruta[punto] - transform.position, Vector3.up);
        }

        if (desplazamiento.sqrMagnitude > .004f)
        {
            Vector3 direccion = desplazamiento.normalized;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direccion), dt * 135);
            if ((!patrulla || tiempo >= pausa) && !Physics.SphereCast(transform.position + Vector3.up * .72f,
                .28f, direccion, out _, .4f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                transform.position = Vector3.MoveTowards(transform.position, transform.position + desplazamiento,
                                                          paso * (Alerta ? 1.48f : 1f) * dt);
                if (cuerpo != null) cuerpo.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(tiempo * 7) * 2);
                if (pisadas && tiempo >= siguientePaso)
                {
                    pisadas.Play();
                    siguientePaso = tiempo + (Alerta ? .41f : .66f);
                }
            }
        }

        return !aSalvo && despejado && Alerta && distancia < 2.65f ? (distancia < 1.1f ? 38f : 15f) * dt : 0;
    }
}
