using TMPro;
using UnityEngine;
using UnityEngine.UI;

// El lienzo del HUD usa Expand. Componemos en un pliego de 1920x1080
// centrado para mantener las teclas y los dos extremos visibles en 4:3 y ultrawide.
public sealed class MesaResonancia
{
    static readonly Color Tinta = new Color32(12,10,14,255);
    static readonly Color Papel = new Color32(255,239,206,255);
    static readonly Color Rojo = new Color32(250,36,57,255);
    static readonly string[] Efectos = {
        "Reduce tu presencia y revela un rastro.",
        "Aturde a las sombras y cruza de golpe.",
        "Recobra la calma y revela un rastro."
    };
    readonly TMP_FontAsset fuente;
    readonly RectTransform raiz, arte, ficha, sello;
    readonly RectTransform[] hojas = new RectTransform[6];
    readonly Image[] cintas = new Image[6];
    readonly TextMeshProUGUI[] etiquetas = new TextMeshProUGUI[6], marcas = new TextMeshProUGUI[6];
    readonly TextMeshProUGUI pareja, resultado, efecto, coste, pie, tituloSello, clave;
    readonly string[] nombres;
    readonly Vector2Int[] recetas;
    readonly float[] costos, esperas;
    readonly bool[] activas;
    float entrada, cambio, golpe;
    int a, b, sugerida;

    public MesaResonancia(RectTransform padre, TMP_FontAsset tipo, string[] nombres, bool[] activas,
                          Vector2Int[] recetas, float[] costos, float[] esperas)
    {
        fuente=tipo; this.nombres=nombres; this.activas=activas;
        this.recetas=recetas; this.costos=costos; this.esperas=esperas;
        raiz=Caja(padre,"Mesa de resonancia",0,0,1920,1080);
        PapelEn(raiz,0,0,9000,5000,Tinta);
        arte=Caja(raiz,"La tinta",0,0,1920,1080);
        var ilustracion=arte.gameObject.AddComponent<RawImage>();
        ilustracion.texture=Resources.Load<Texture2D>("Resonancia");
        ilustracion.raycastTarget=false;
        var cab=Caja(raiz,"Portada",-518,368,780,220,5);
        PapelEn(cab,-112,108,492,46,Tinta,-1);
        Texto(cab,"D I R E C C I Ó N    /    U M B R A L",-112,108,482,23,Papel);
        Texto(cab,"FUSIÓN",-59,-10,755,164,Tinta,true);
        Texto(cab,"FUSIÓN",-71,-1,755,164,Papel,true);
        PapelEn(cab,128,-83,445,45,Tinta,-3);
        Texto(cab,"D E   H A B I L I D A D E S",128,-83,430,25,Papel,false,-3);
        for(int i=0;i<6;i++)
        {
            var fila=hojas[i]=Caja(raiz,nombres[i],-513,172-i*99,720,80,3-i*.34f);
            PapelEn(fila,-18,-5,698,75,Tinta,-.9f);
            cintas[i]=PapelEn(fila,-4,2,692,75,Tinta);
            var n=PapelEn(fila,-316,4,88,86,Papel,i%2==0?5:-6);
            Texto(n.rectTransform,(1+i).ToString(),0,3,86,67,Tinta,true);
            etiquetas[i]=Texto(fila,nombres[i].ToUpperInvariant(),-78,3,346,47,Papel,true);
            etiquetas[i].alignment=TextAlignmentOptions.MidlineLeft;
            marcas[i]=Texto(fila,"",212,0,226,23,Papel);
        }

        ficha=Caja(raiz,"Receta",438,-229,886,309,3);
        PapelEn(ficha,35,3,1110,319,Papel,-1);
        PapelEn(ficha,41,-4,1100,310,Tinta);
        PapelEn(ficha,-191,135,529,55,Rojo,1);
        pareja=Texto(ficha,"",-191,137,505,30,Papel,true,1);
        resultado=Texto(ficha,"",6,52,882,72,Papel,true);
        efecto=Texto(ficha,"",0,-32,884,34,Papel);
        coste=Texto(ficha,"",0,-98,884,26,Rojo);
        PapelEn(raiz,0,-494,2600,101,Tinta);
        PapelEn(raiz,-709,-443,488,8,Papel);
        pie=Texto(raiz,"",0,-487,1806,31,Papel);
        sello=Caja(raiz,"Habilidad creada",0,0,1920,1080,-6);
        PapelEn(sello,0,-9,2800,308,Papel,1);
        PapelEn(sello,0,0,2750,291,Tinta);
        PapelEn(sello,-411,141,730,73,Rojo,-2);
        Texto(sello,"R E S O N A N C I A   /   C R E A D A",-411,141,710,31,Papel,true,-2);
        tituloSello=Texto(sello,"",0,20,1740,139,Papel,true);
        clave=Texto(sello,"",0,-97,1580,36,Papel);
        Cerrar();
    }

    public void Abrir()
    {
        raiz.SetAsLastSibling();
        raiz.gameObject.SetActive(true);
        sello.gameObject.SetActive(false);
        entrada=Time.time;
        Elegir(-1,-1,-1);
        Animar();
    }

    public void Elegir(int primera,int segunda,int receta,string error=null)
    {
        a=primera; b=segunda; sugerida=-1;
        cambio=Time.time;
        if(a>=0)
            for(int i=0;i<recetas.Length;i++)
            {
                Vector2Int par=recetas[i];
                if(par.x!=a && par.y!=a) continue;
                sugerida=par.x==a?par.y:par.x;
                if(b<0) receta=i;
                break;
            }
        for(int i=0;i<6;i++)
        {
            bool marcada=a==i || b==i;
            bool posible=i==sugerida && !marcada && activas[i];
            cintas[i].color=marcada?Papel:Tinta;
            etiquetas[i].color=marcada?Tinta:activas[i]?Papel:Color.gray;
            marcas[i].color=marcada?Tinta:posible?Rojo:Papel;
            marcas[i].text=!activas[i]?"BLOQUEADA":a==i?"ELEGIDA  /  01":b==i?"ELEGIDA  /  02":
                posible?"+  COMPATIBLE":$"{costos[i]:0}  CORDURA";
        }
        if(receta<0)
        {
            pareja.text="MESA DE RESONANCIA";
            resultado.text="ELIGE DOS HOJAS";
            efecto.text="La tinta revelará qué recuerdos se unen.";
            coste.text="01 + 02      /      05 + 06      /      03 + 04";
        }
        else
        {
            int r=receta+6;
            pareja.text=nombres[a].ToUpperInvariant()+"  +  "+nombres[sugerida].ToUpperInvariant();
            resultado.text=nombres[r].ToUpperInvariant();
            efecto.text=Efectos[receta];
            coste.text=$"TECLA  {r+1}      /      {costos[r]:0}  CORDURA      /      {esperas[r]:0} s  DE RECARGA";
        }
        string accion=error??(b>=0?"[ ENTER ]  Fusionar":a>=0?"[ 1–6 ]  Elige la segunda hoja":"[ 1–6 ]  Elige la primera hoja");
        pie.text=accion+"          /          [ RETROCESO ]  Deshacer          /          [ ESC ]  Salir";
    }

    public void Confirmar(int indice)
    {
        golpe=Time.time;
        tituloSello.text=nombres[indice].ToUpperInvariant();
        clave.text=$"[ {indice+1} ]    {Efectos[indice-6]}";
        sello.gameObject.SetActive(true);
        Animar();
    }

    public void Animar()
    {
        if(!raiz.gameObject.activeSelf) return;
        float t=Time.time-entrada, dt=Time.time-cambio;
        arte.localScale=Vector3.one*(1.012f+.012f*Mathf.Cos(t*1.8f)+.19f*Mathf.Exp(-11*t));
        ficha.anchoredPosition=new(438+817*Mathf.Exp(-14*t)+58*Mathf.Exp(-17*dt),-229);
        for(int i=0;i<6;i++)
        {
            float x=-496-i*10 + (a==i||b==i?87:i==sugerida?33+7*Mathf.Sin(t*7):0);
            float llegada=Mathf.SmoothStep(0,1,(t-i*.043f)/.22f);
            hojas[i].anchoredPosition=new(x-900*(1-llegada),172-i*99);
        }
        if(sello.gameObject.activeSelf)
        {
            float u=Time.time-golpe;
            sello.localScale=Vector3.one*(1+.52f*Mathf.Exp(-17*u)+.02f*u);
            sello.anchoredPosition=new(0,433*Mathf.Exp(-23*u));
        }
    }

    public void Cerrar()=>raiz.gameObject.SetActive(false);
    static RectTransform Caja(RectTransform p,string nombre,float x,float y,float w,float h,float giro=0)
    {
        var r=(RectTransform)new GameObject(nombre,typeof(RectTransform)).transform;
        r.SetParent(p,false);
        r.anchoredPosition=new(x,y);
        r.sizeDelta=new(w,h);
        r.localRotation=Quaternion.Euler(0,0,giro);
        return r;
    }
    static Image PapelEn(RectTransform p,float x,float y,float w,float h,Color tono,float giro=0)
    {
        var f=Caja(p,"Recorte",x,y,w,h,giro).gameObject.AddComponent<Image>();
        f.color=tono; f.raycastTarget=false;
        return f;
    }
    TextMeshProUGUI Texto(RectTransform p,string s,float x,float y,float w,int tam,Color tono,bool cursiva=false,float giro=0)
    {
        var tmp=Caja(p,"Tinta",x,y,w,tam*1.45f,giro).gameObject.AddComponent<TextMeshProUGUI>();
        if(fuente) tmp.font=fuente;
        tmp.fontStyle=cursiva?FontStyles.Italic|FontStyles.Bold:FontStyles.Bold;
        tmp.characterSpacing=cursiva?-3:1;
        tmp.textWrappingMode=TextWrappingModes.NoWrap;
        tmp.enableAutoSizing=true;
        tmp.fontSizeMax=tam; tmp.fontSizeMin=tam*.65f;
        tmp.color=tono; tmp.alignment=TextAlignmentOptions.Center;
        tmp.text=s; tmp.raycastTarget=false;
        return tmp;
    }
}
