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
    float pensarHasta;

    public PrologoInterfaz(RectTransform raiz, TMP_FontAsset fuente)
    {
        this.fuente = fuente;
        pista = Etiqueta(raiz, "Objetivo", 25, TextAlignmentOptions.BottomLeft, new(0, 0), new(44, 112), new(1120, 64));
        habilidades = Etiqueta(raiz, "Habilidades", 23, TextAlignmentOptions.BottomLeft, new(0, 0), new(44, 48), new(1810, 64));
        Etiqueta(raiz, "Controles", 19, TextAlignmentOptions.BottomLeft, new(0, 0), new(44, 21), new(1100, 24)).text =
            "WASD mover · Ratón mirar · E interactuar · Ctrl sigilo · Shift correr";
        pensamiento = Etiqueta(raiz, "Pensamiento", 33, TextAlignmentOptions.Center, new(.5f, .17f), Vector2.zero, new(1210, 76));
        pensamiento.fontStyle = FontStyles.Italic;
        pensamiento.gameObject.SetActive(false);

        var fondo = new GameObject("Recuerdo o fusión", typeof(RectTransform), typeof(Image));
        var caja = fondo.GetComponent<RectTransform>();
        caja.SetParent(raiz, false);
        caja.anchorMin = Vector2.zero;
        caja.anchorMax = Vector2.one;
        caja.offsetMin = caja.offsetMax = Vector2.zero;
        fondo.GetComponent<Image>().color = new Color(.018f, .024f, .033f, .985f);
        ventana = fondo;

        var foto = new GameObject("Ilustración", typeof(RectTransform), typeof(RawImage));
        ilustracion = foto.GetComponent<RawImage>();
        ilustracion.raycastTarget = false;
        Colocar(foto.GetComponent<RectTransform>(), caja, new(.5f, .62f), Vector2.zero, new(1040, 535));
        seccion = Etiqueta(caja, "Sección", 22, TextAlignmentOptions.Center, new(.5f, .92f), Vector2.zero, new(1000, 38));
        seccion.color = new Color(.79f, .63f, .42f);
        titulo = Etiqueta(caja, "Título", 65, TextAlignmentOptions.Center, new(.5f, .29f), Vector2.zero, new(1200, 90));
        titulo.fontStyle = FontStyles.Bold;
        relato = Etiqueta(caja, "Relato", 31, TextAlignmentOptions.Center, new(.5f, .195f), Vector2.zero, new(1000, 130));
        pie = Etiqueta(caja, "Continuar", 21, TextAlignmentOptions.Center, new(.5f, .072f), Vector2.zero, new(1100, 44));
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
        ventana.transform.SetAsLastSibling();
        ventana.SetActive(true);
    }

    public void Ocultar() => ventana.SetActive(false);

    public void Mensaje(string mensaje) => pie.text = mensaje + "  ·  1–6 para elegir · Esc para cerrar";

    public void Pensamiento(string frase, float hasta)
    {
        pensamiento.text = frase;
        pensarHasta = hasta;
        pensamiento.gameObject.SetActive(true);
    }

    public void Actualizar(string objetivo, bool[] activa, float[] disponible, string[] nombre)
    {
        pista.text = objetivo;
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
