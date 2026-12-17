using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class PrologoInterfaz
{
    readonly TMP_FontAsset fuente;
    readonly TextMeshProUGUI pista, habilidades, seccion, titulo, relato, pie, pensamiento;
    readonly GameObject ventana;
    readonly RawImage ilustracion;
    readonly StringBuilder texto = new();
    float pensarHasta, pensarDesde, abrirDesde;
    readonly TextMeshProUGUI controles, accion;
    float activada;

    public PrologoInterfaz(RectTransform raiz, TMP_FontAsset fuente)
    {
        this.fuente = fuente;
        pista = Etiqueta(raiz, "Objetivo", 26, TextAlignmentOptions.BottomLeft, new(0, 0), new(44, 92), new(1260, 50));
        pista.color = new Color(.95f,.8f,.61f);
        habilidades = Etiqueta(raiz, "Habilidades", 23, TextAlignmentOptions.BottomLeft, new(0, 0), new(44, 48), new(1810, 64));
        controles = Etiqueta(raiz, "Controles", 20, TextAlignmentOptions.BottomLeft, new(0, 0), new(44, 21), new(1100, 25));
        controles.text =
            "WASD mover · Ratón mirar · E interactuar · Ctrl sigilo · Shift correr";
        pensamiento = Etiqueta(raiz, "Pensamiento", 34, TextAlignmentOptions.Center, new(.5f, .27f), Vector2.zero, new(1270, 82));
        pensamiento.fontStyle = FontStyles.Italic;
        pensamiento.gameObject.SetActive(false);

        accion=Etiqueta(raiz,"Habilidad activa",30,TextAlignmentOptions.TopLeft,new(0,1),new(40,-127),new(710,74));
        accion.fontStyle=FontStyles.Bold | FontStyles.Italic;
        accion.color=new Color(1f,.80f,.59f);
        accion.gameObject.SetActive(false);

        var fondo = new GameObject("Recuerdo", typeof(RectTransform), typeof(Image));
        var caja = fondo.GetComponent<RectTransform>();
        caja.SetParent(raiz, false);
        caja.anchorMin = Vector2.zero;
        caja.anchorMax = Vector2.one;
        caja.offsetMin = caja.offsetMax = Vector2.zero;
        fondo.GetComponent<Image>().color = new Color(.022f, .029f, .038f, 1f);
        ventana = fondo;

        var foto = new GameObject("Ilustración", typeof(RectTransform), typeof(RawImage));
        ilustracion = foto.GetComponent<RawImage>();
        ilustracion.raycastTarget = false;
        Colocar(foto.GetComponent<RectTransform>(), caja, new(.5f, .63f), Vector2.zero, new(928, 522));
        seccion = Etiqueta(caja, "Sección", 22, TextAlignmentOptions.Center, new(.5f, .92f), Vector2.zero, new(1000, 38));
        seccion.color = new Color(.79f, .63f, .42f);
        titulo = Etiqueta(caja, "Título", 57, TextAlignmentOptions.Center, new(.5f, .296f), Vector2.zero, new(1200, 80));
        titulo.fontStyle = FontStyles.Bold;
        relato = Etiqueta(caja, "Relato", 31, TextAlignmentOptions.Center, new(.5f, .195f), Vector2.zero, new(1000, 130));
        pie = Etiqueta(caja, "Continuar", 25, TextAlignmentOptions.Center, new(.5f, .078f), Vector2.zero, new(1590, 68));
        pie.color = new Color(.73f, .68f, .59f);
        ventana.SetActive(false);
    }

    public void Mostrar(string categoria, string nombre, string cuerpo, string ayuda, Texture imagen)
    {
        seccion.text = categoria;
        titulo.text = nombre;
        relato.text = cuerpo;
        pie.text = ayuda;
        ilustracion.texture = imagen;
        ilustracion.enabled = imagen != null;
        titulo.rectTransform.anchoredPosition = imagen != null ? Vector2.zero : Vector2.up * 310;
        relato.rectTransform.anchoredPosition = imagen != null ? Vector2.zero : Vector2.up * 230;
        abrirDesde = Time.time;
        ilustracion.color = new Color(1,1,1,0);
        pensamiento.gameObject.SetActive(false);
        ventana.transform.SetAsLastSibling();
        ventana.SetActive(true);
    }

    public void Animar()
    {
        if (accion.gameObject.activeSelf)
        {
            float t=Time.time-activada;
            accion.alpha=Mathf.Clamp01((2.8f-t)*3);
            accion.rectTransform.anchoredPosition=new(40-95*Mathf.Exp(-20*t),-127);
            if(t>2.8f) accion.gameObject.SetActive(false);
        }
        if(ventana.activeSelf && ilustracion.enabled)
        {
            float t = Time.time-abrirDesde;
            ilustracion.color = new Color(1,1,1,Mathf.SmoothStep(0,1,t/.48f));
            ilustracion.rectTransform.localScale = Vector3.one*Mathf.SmoothStep(.94f,1.045f,t/6.15f);
        }
        if (pensamiento.gameObject.activeSelf)
            pensamiento.alpha = Mathf.Clamp01(Mathf.Min(Time.time-pensarDesde,pensarHasta-Time.time)*3);
    }

    public void Ocultar() => ventana.SetActive(false);

    public void Activar(int indice,string nombre,float coste)
    {
        activada=Time.time;
        accion.gameObject.SetActive(true);
        accion.text=$"[{indice+1}]  {nombre}   /   -{coste:0} cordura";
    }

    public void InterrumpirPensamiento()
    {
        if(pensamiento.gameObject.activeSelf) pensamiento.gameObject.SetActive(false);
    }

    public void Pensamiento(string frase, float hasta)
    {
        pensamiento.text = frase;
        pensarHasta = hasta;
        pensarDesde = Time.time;
        pensamiento.alpha = 0;
        pensamiento.gameObject.SetActive(true);
    }

    public void Actualizar(string objetivo, bool[] activa, float[] disponible, string[] nombre)
    {
        pista.text = objetivo;
        controles.enabled = !activa[0];
        if (pensamiento.gameObject.activeSelf && Time.time >= pensarHasta)
            pensamiento.gameObject.SetActive(false);
        texto.Clear();
        for (int i = 0; i < activa.Length; i++)
        {
            if (!activa[i]) continue;
            if (texto.Length > 0) texto.Append("    ");
            texto.Append('[').Append(i + 1).Append("] ").Append(nombre[i]);
            int segundos = Mathf.CeilToInt(disponible[i] - Time.time);
            if (segundos > 0) texto.Append(' ').Append(segundos).Append('s');
        }
        habilidades.fontSize = activa[6] && activa[7] && activa[8] ? 20 : 23;
        habilidades.SetText(texto);
    }

    TextMeshProUGUI Etiqueta(RectTransform padre, string nombre, int tamaño, TextAlignmentOptions alineacion,
                             Vector2 ancla, Vector2 posicion, Vector2 tamanoCaja)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
        var etiqueta = go.GetComponent<TextMeshProUGUI>();
        Colocar(etiqueta.rectTransform, padre, ancla, posicion, tamanoCaja);
        if (fuente) etiqueta.font = fuente;
        etiqueta.fontSize = tamaño;
        etiqueta.color = new Color(.87f, .86f, .82f);
        etiqueta.alignment = alineacion;
        etiqueta.raycastTarget = false;
        return etiqueta;
    }

    static void Colocar(RectTransform hijo, RectTransform padre, Vector2 ancla, Vector2 posicion, Vector2 tamaño)
    {
        hijo.SetParent(padre, false);
        hijo.anchorMin = hijo.anchorMax = hijo.pivot = ancla;
        hijo.anchoredPosition = posicion;
        hijo.sizeDelta = tamaño;
    }
}
