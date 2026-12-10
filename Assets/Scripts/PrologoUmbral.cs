using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public sealed class PrologoUmbral : MonoBehaviour
{
    [System.Serializable]
    public sealed class Momento
    {
        public Vector3 posición;
        public float radio;
        [TextArea] public string frase;
        public bool campana;
        [System.NonSerialized] public bool visto;
    }

    static readonly string[] Nombres = { "Curiosidad", "Resguardo", "Calma", "Eco", "Inquietud", "Rencor",
                                          "Acecho Lúcido", "Embestida Sombría", "Resonancia Clara" };
    static readonly float[] Costos = { 5, 10, 6, 13, 14, 20, 13, 27, 12 };
    static readonly float[] Esperas = { 4, 12, 11, 8, 7, 14, 12, 15, 13 };
    static readonly string[] Memorias = {
        "Al fondo del salón, alguien levantó la mano. Durante un instante quisiste saber la respuesta.",
        "Desde el banco del fondo podías escuchar sin que nadie te mirara.",
        "La luz de la tarde seguía ahí cuando el último pupitre dejó de sonar.",
        "El timbre ya había acabado. Algo lo repitió desde el otro extremo.",
        "Las patas de las sillas arañaban el suelo. Tenías que salir antes que los demás.",
        "Nadie dijo nada. Años después todavía recuerdas hacia dónde miraron.",
        "El sol pasaba entre las persianas de Dirección. Recuerdas que alguna vez te sentiste a salvo aquí."
    };
    static readonly Vector2Int[] Recetas = { new(0, 1), new(4, 5), new(2, 3) };
    static readonly Key[] Teclas = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6,
                                     Key.Digit7, Key.Digit8, Key.Digit9 };

    public JugadorPrimeraPersona jugador;
    public SistemaCordura cordura;
    public HUDJuego hud;
    public ObjetoInteractuable[] fragmentos;
    public ObjetoInteractuable recuerdo, mesaFusion, salida;
    public PresenciaPrologo[] presencias;
    public GameObject pasoHall, pasoEscalera, oficinaOscura, oficinaRestaurada;
    public GameObject[] sucesos;
    public Transform[] puntosSeguros;
    public Texture2D[] ilustraciones;
    public AudioClip[] sonidosMemoria;
    public AudioClip campana, vozFinal;
    public AudioSource ambiente, sonido;
    public Volume volumen;
    public Light luzPulso;
    public int semillaFija;
    public Momento[] relato;

    readonly bool[] desbloqueada = new bool[9];
    readonly float[] disponible = new float[9];
    PrologoInterfaz interfaz;
    Vignette viñeta;
    ColorAdjustments color;
    int semilla, sector, primeraFusion = -1;
    bool restaurado, enMemoria, fusionando, cerrado;
    float ocultoHasta, calmoHasta, respiroHasta, pulsoHasta;
    float siguientePensamiento;
    Vector3[] posiciónSucesos;

    void Start()
    {
        jugador.PermiteSigilo = true;
        hud.ReintentoEnPuntoSeguro = Reintentar;
        cordura.AlColapsar += Colapsar;
        if (volumen && volumen.sharedProfile && volumen.sharedProfile.components.TrueForAll(componente => componente != null))
        {
            var perfil = volumen.profile;
            perfil.TryGet(out viñeta);
            perfil.TryGet(out color);
        }

        semilla = semillaFija == 0 ? Random.Range(1, int.MaxValue) : semillaFija;
        var variantes = new System.Random(semilla);
        int[] asignadas = { 0, 1, 2, 3, 4, 5 };
        for (int i = asignadas.Length - 1; i > 1; i--)
        {
            int otra = variantes.Next(1, i + 1);
            (asignadas[i], asignadas[otra]) = (asignadas[otra], asignadas[i]);
        }
        for (int i = 0; i < fragmentos.Length; i++)
        {
            int habilidad = asignadas[i];
            fragmentos[i].AlUsar += objeto => StartCoroutine(Despertar(habilidad, objeto));
        }
        posiciónSucesos = new Vector3[sucesos.Length];
        for (int i = 0; i < sucesos.Length; i++)
        {
            posiciónSucesos[i] = sucesos[i].transform.localPosition;
            sucesos[i].SetActive(variantes.Next(2) == 0);
        }
        for (int i = 0; i < presencias.Length; i++) presencias[i].Reiniciar(semilla + i);
        recuerdo.AlUsar += objeto => StartCoroutine(Despertar(6, objeto));
        mesaFusion.AlUsar += _ => AbrirFusion();
        salida.AlUsar += _ => IntentarSalir();
        interfaz = new PrologoInterfaz(hud.Raiz, hud.fuente);
        foreach (var momento in relato) momento.visto = false;
    }

    void OnDestroy()
    {
        if (cordura) cordura.AlColapsar -= Colapsar;
    }

    void Update()
    {
        if (interfaz == null || cerrado) return;
        var teclas = Keyboard.current;
        if (enMemoria || hud.JuegoTerminado) return;
        if (fusionando)
        {
            if (teclas?.escapeKey.wasPressedThisFrame == true) CerrarFusion();
            else if (teclas != null)
                for (int i = 0; i < 6; i++) if (teclas[Teclas[i]].wasPressedThisFrame) ElegirFusion(i);
            return;
        }

        Vector3 posicion = jugador.transform.position;
        if (PuedenAvanzar() && posicion.z > 57.2f)
        {
            StartCoroutine(Cierre());
            return;
        }
        ContarAlCaminar(posicion);
        bool enOficina = restaurado && posicion.x > 2.35f && posicion.z > 38 && posicion.z < 46;
        if (posicion.z > 33) sector = 2;
        else if (posicion.z > 17 && sector < 1) sector = 1;
        bool aSalvo = posicion.z < 15.5f || enOficina || Time.time < respiroHasta;
        float presión = 0;
        foreach (var presencia in presencias)
            presión += presencia.Vigilar(jugador, aSalvo, Time.time < ocultoHasta);
        if (presión > 0) cordura.ModificarCordura(-presión * (Time.time < calmoHasta ? .34f : 1f));
        else if (enOficina || Time.time < calmoHasta) cordura.ModificarCordura((enOficina ? 12 : 3) * Time.deltaTime);

        float desgaste = 1 - cordura.corduraActual / cordura.corduraMaxima;
        if (viñeta) viñeta.intensity.value = .24f + desgaste * .45f;
        if (color) color.saturation.value = -12f - desgaste * 58;
        if (ambiente) ambiente.pitch = 1f - desgaste * .25f;
        if (luzPulso) luzPulso.intensity = Mathf.Max(0, pulsoHasta - Time.time) * .45f;
        for (int i = 0; i < sucesos.Length; i++)
            if (sucesos[i].activeSelf)
                sucesos[i].transform.localPosition = posiciónSucesos[i] + Vector3.up * (Mathf.Sin(Time.time * .9f + i) * .13f);
        interfaz.Actualizar(Pista(), desbloqueada, disponible, Nombres);

        if (teclas == null || hud.LecturaAbierta || jugador.Bloqueado) return;
        for (int i = 0; i < Teclas.Length; i++) if (teclas[Teclas[i]].wasPressedThisFrame) Usar(i);
    }

    void ContarAlCaminar(Vector3 posicion)
    {
        if (hud.LecturaAbierta || Time.time < siguientePensamiento) return;
        foreach (var momento in relato)
        {
            if (momento.visto || (momento.posición - posicion).sqrMagnitude > momento.radio * momento.radio) continue;
            momento.visto = true;
            siguientePensamiento = Time.time + 4.2f;
            interfaz.Pensamiento(momento.frase, siguientePensamiento);
            if (momento.campana && campana) sonido.PlayOneShot(campana, .36f);
            break;
        }
    }

    void IntentarSalir()
    {
        if (PuedenAvanzar()) StartCoroutine(Cierre());
        else Aviso("Aún queda algo por recordar en esta planta.");
    }

    string Pista()
    {
        if (!desbloqueada[0]) return "Sigue el resplandor al interior de la sala.";
        if (!restaurado) return "Explora las salas y busca el recuerdo de Dirección.";
        if (!TodasLasBases()) return "Recorre las salas y despierta las habilidades que faltan.";
        if (!AlgunaFusion()) return "Combina dos habilidades en el escritorio de Dirección.";
        return "Cruza el último pasillo hacia la escalera.";
    }

    IEnumerator Despertar(int indice, ObjetoInteractuable objeto)
    {
        enMemoria = jugador.Bloqueado = true;
        hud.MostrarAviso(null);
        string titulo = indice == 6 ? "El recuerdo de Dirección" : Nombres[indice];
        interfaz.Mostrar("Recuerdo", titulo, Memorias[indice], "E / Espacio para volver", ilustraciones[indice]);
        if (ambiente) ambiente.volume = .07f;
        if (sonidosMemoria[indice]) sonido.PlayOneShot(sonidosMemoria[indice]);
        yield return new WaitForSecondsRealtime(1.15f);
        float acaba = Time.unscaledTime + 5f;
        while (Time.unscaledTime < acaba && Keyboard.current?.eKey.wasPressedThisFrame != true &&
               Keyboard.current?.spaceKey.wasPressedThisFrame != true) yield return null;
        interfaz.Ocultar();
        if (ambiente) ambiente.volume = .38f;
        respiroHasta = Time.time + 1.2f;
        if (indice == 6)
        {
            restaurado = true;
            oficinaOscura.SetActive(false);
            oficinaRestaurada.SetActive(true);
            cordura.AgregarRecuerdo("Dirección");
            mesaFusion.gameObject.SetActive(true);
            Aviso("El recuerdo devuelve luz a Dirección.");
        }
        else
        {
            desbloqueada[indice] = true;
            Aviso(Nombres[indice] + " despierta  [" + (indice + 1) + "]");
            if (indice == 0) pasoHall.SetActive(false);
        }
        objeto.gameObject.SetActive(false);
        enMemoria = jugador.Bloqueado = false;
        RevisarSalida();
    }

    void Usar(int indice)
    {
        if (!desbloqueada[indice]) { Aviso("Esa habilidad aún no despierta."); return; }
        if (Time.time < disponible[indice]) { Aviso("Dale tiempo a " + Nombres[indice] + "."); return; }
        if (cordura.corduraActual <= Costos[indice]) { Aviso("Te falta cordura."); return; }
        disponible[indice] = Time.time + Esperas[indice];
        cordura.ModificarCordura(-Costos[indice]);

        switch (indice)
        {
            case 0: Pulso(true); break;
            case 1: ocultoHasta = Time.time + 5; break;
            case 2: calmoHasta = Time.time + 5; break;
            case 3: Eco(); break;
            case 4: jugador.Impulsar(3.4f); break;
            case 5: Desorientar(4); break;
            case 6: ocultoHasta = Time.time + 6; Pulso(false); break;
            case 7: Desorientar(5); jugador.Impulsar(4.3f); break;
            case 8: calmoHasta = Time.time + 7; Pulso(false); break;
        }
    }

    void Pulso(bool dejaRastro)
    {
        pulsoHasta = Time.time + 3;
        float distancia = float.PositiveInfinity;
        Vector3 destino = restaurado ? salida.transform.position : recuerdo.transform.position;
        foreach (var fragmento in fragmentos)
        {
            if (!fragmento.isActiveAndEnabled) continue;
            float metros = Vector3.Distance(fragmento.transform.position, jugador.transform.position);
            if (metros < distancia) { distancia = metros; destino = fragmento.transform.position; }
        }
        foreach (var presencia in presencias)
        {
            float metros = Vector3.Distance(presencia.transform.position, jugador.transform.position);
            if (dejaRastro && metros < 2.5f) presencia.Distraer(jugador.transform.position, 2);
            if (metros < 5 && metros < distancia) { distancia = metros; destino = presencia.transform.position + Vector3.up; }
        }
        if (luzPulso) luzPulso.transform.position = destino;
        Vector3 hacia = Quaternion.Inverse(jugador.transform.rotation) * (destino - jugador.transform.position);
        string lado = Mathf.Abs(hacia.x) > Mathf.Abs(hacia.z) ? hacia.x > 0 ? "a tu derecha" : "a tu izquierda" : hacia.z > 0 ? "delante de ti" : "a tu espalda";
        Aviso("Algo responde " + lado + ".");
        if (campana) sonido.PlayOneShot(campana, .3f);
    }

    void Eco()
    {
        Vector3 inicio = jugador.camaraJugador.position;
        Vector3 direccion = jugador.camaraJugador.forward;
        Vector3 lugar = Physics.Raycast(inicio, direccion, out RaycastHit golpe, 7) ? golpe.point : inicio + direccion * 7;
        foreach (var presencia in presencias)
            if (Vector3.Distance(lugar, presencia.transform.position) < 9) presencia.Distraer(lugar, 4);
        if (campana) AudioSource.PlayClipAtPoint(campana, lugar, .55f);
        Aviso("El eco se separa de ti.");
    }

    void Desorientar(float duración)
    {
        foreach (var presencia in presencias)
            if (Vector3.Distance(presencia.transform.position, jugador.transform.position) < 5) presencia.Desorientar(duración);
        hud.Destello(new Color(.28f, .34f, .46f, .38f), .45f);
    }

    void AbrirFusion()
    {
        fusionando = jugador.Bloqueado = true;
        primeraFusion = -1;
        interfaz.Mostrar("Dirección", "Resonancia", "Selecciona dos habilidades despiertas.\n1 Curiosidad  +  2 Resguardo\n5 Inquietud  +  6 Rencor\n3 Calma  +  4 Eco", "1–6 para elegir · Esc para cerrar", null);
    }

    void ElegirFusion(int indice)
    {
        if (!desbloqueada[indice]) { interfaz.Mensaje("Esa habilidad aún no despierta."); return; }
        if (primeraFusion < 0) { primeraFusion = indice; interfaz.Mensaje(Nombres[indice] + " espera otra habilidad."); return; }
        for (int i = 0; i < Recetas.Length; i++)
        {
            var par = Recetas[i];
            if ((par.x != indice || par.y != primeraFusion) && (par.y != indice || par.x != primeraFusion)) continue;
            desbloqueada[6 + i] = true;
            CerrarFusion();
            RevisarSalida();
            Aviso(Nombres[6 + i] + " resuena  [" + (7 + i) + "]");
            return;
        }
        primeraFusion = -1;
        interfaz.Mensaje("No hay resonancia entre esas habilidades.");
    }

    void CerrarFusion()
    {
        interfaz.Ocultar();
        fusionando = jugador.Bloqueado = false;
    }

    bool TodasLasBases()
    {
        for (int i = 0; i < 6; i++) if (!desbloqueada[i]) return false;
        return true;
    }
    bool AlgunaFusion() => desbloqueada[6] || desbloqueada[7] || desbloqueada[8];
    bool PuedenAvanzar() => restaurado && TodasLasBases() && AlgunaFusion();
    void RevisarSalida() => pasoEscalera.SetActive(!PuedenAvanzar());
    void Aviso(string frase) => hud.MostrarMensajeGrande(frase, 2.6f);
    void Colapsar() => hud.MostrarMuerte("La presencia borró lo poco que recordabas.");

    void Reintentar()
    {
        jugador.VolverA(puntosSeguros[restaurado ? 3 : sector]);
        cordura.ModificarCordura(75 - cordura.corduraActual);
        respiroHasta = Time.time + 3;
        ocultoHasta = calmoHasta = 0;
        System.Array.Clear(disponible, 0, disponible.Length);
        for (int i = 0; i < presencias.Length; i++) presencias[i].Reiniciar(semilla + i);
    }

    IEnumerator Cierre()
    {
        cerrado = jugador.Bloqueado = true;
        hud.MostrarAviso(null);
        if (ambiente) ambiente.Stop();
        if (vozFinal) sonido.PlayOneShot(vozFinal);
        interfaz.Mostrar("", "", "", "", null);
        yield return new WaitForSecondsRealtime(vozFinal ? vozFinal.length + .2f : 2f);
        interfaz.Mostrar("", "Umbral", "Fin del prólogo", "", null);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
