using System.IO;
using UnityEditor;
using UnityEngine;

public static class TexturasUmbral
{
    public const string Ruta = "Assets/Prologo/Acabado";
    static readonly string[] Escuela = { "Hormigón", "Pizarra", "Acero", "Vidrio" };
    static readonly string[] Presencias = { "Basalto", "Cuero", "Lana", "Paño" };

    public static int Preparar(string atlasEscuela, string atlasPresencias)
    {
        Directory.CreateDirectory(Ruta);
        EscribirAtlas(atlasEscuela, Escuela);
        EscribirAtlas(atlasPresencias, Presencias);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        foreach (string nombre in Escuela)
            Importar(nombre, nombre == "Acero" || nombre == "Pizarra");
        foreach (string nombre in Presencias) Importar(nombre, false);
        return Escuela.Length + Presencias.Length;
    }

    static void EscribirAtlas(string archivo, string[] superficies)
    {
        var atlas = new Texture2D(2, 2, TextureFormat.RGB24, false);
        try
        {
            if (!atlas.LoadImage(File.ReadAllBytes(archivo))) throw new IOException("No se pudo leer " + archivo);
            for (int i = 0; i < superficies.Length; i++)
                EscribirSuperficie(atlas, i, superficies[i]);
        }
        finally { Object.DestroyImmediate(atlas); }
    }

    static void EscribirSuperficie(Texture2D atlas, int índice, string nombre)
    {
        const int lado = 512;
        var pigmento = new Color[lado * lado];
        var relieve = new Color[lado * lado];
        var metal = new Color[lado * lado];
        float x0 = índice % 2 * .5f + .017f;
        float y0 = (índice < 2 ? .5f : 0f) + .017f;
        const float recorte = .466f;
        for (int y = 0; y < lado; y++)
        for (int x = 0; x < lado; x++)
        {
            float u = (x + .5f) / lado;
            float v = (y + .5f) / lado;
            Color cuadrante(float a, float b) => atlas.GetPixelBilinear(x0 + a * recorte, y0 + b * recorte);
            var color = cuadrante(u,v);
            float bordeU = Mathf.Clamp01((.10f - Mathf.Min(u,1-u))/.10f) * .5f;
            float bordeV = Mathf.Clamp01((.10f - Mathf.Min(v,1-v))/.10f) * .5f;
            Color opuesto = Color.Lerp(cuadrante(u,1-v), cuadrante(1-u,1-v), bordeU);
            color = Color.Lerp(Color.Lerp(color,cuadrante(1-u,v),bordeU),opuesto,bordeV);
            if (nombre == "Pizarra")
            {
                float distancia = Mathf.Min(Mathf.Min(u,1-u),Mathf.Min(v,1-v));
                Color mortero = new Color(.13f,.14f,.151f);
                color = Color.Lerp(mortero,color,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.006f,.016f,distancia)));
            }
            pigmento[y*lado+x] = color;
        }

        float C(int x,int y) => pigmento[((y+lado)%lado)*lado + (x+lado)%lado].grayscale;
        float fuerza = nombre == "Vidrio" ? 2.6f : nombre == "Lana" ? 1.75f : 2.1f;
        for (int y = 0; y < lado; y++)
        for (int x = 0; x < lado; x++)
        {
            float dx = (C(x+1,y) - C(x-1,y)) + .42f*(C(x+3,y)-C(x-3,y));
            float dy = (C(x,y+1) - C(x,y-1)) + .42f*(C(x,y+3)-C(x,y-3));
            Vector3 normal = new Vector3(-dx*fuerza,-dy*fuerza,1).normalized;
            relieve[y*lado+x] = new Color(.5f + normal.x*.5f,.5f + normal.y*.5f,.5f + normal.z*.5f,1);
            float humedad = Mathf.InverseLerp(.24f,.66f,C(x,y));
            metal[y*lado+x] = nombre == "Acero" ? new Color(.63f,0,0,.27f+.29f*humedad) :
                                                   new Color(.035f,0,0,.32f+.42f*(1-humedad));
        }
        Guardar(nombre, "", pigmento, lado);
        Guardar(nombre, " N", relieve, lado);
        if (nombre == "Acero" || nombre == "Pizarra") Guardar(nombre, " M", metal, lado);
    }

    static void Guardar(string nombre,string sufijo,Color[] píxeles,int lado)
    {
        var textura = new Texture2D(lado,lado,TextureFormat.RGBA32,false);
        textura.SetPixels(píxeles);
        File.WriteAllBytes($"{Ruta}/{nombre}{sufijo}.png",textura.EncodeToPNG());
        Object.DestroyImmediate(textura);
    }

    static void Importar(string nombre,bool metálico)
    {
        Ajustar(nombre, "", false, true);
        Ajustar(nombre, " N", true, false);
        if (metálico) Ajustar(nombre, " M", false, false);
    }

    static void Ajustar(string nombre,string sufijo,bool normal,bool srgb)
    {
        var importer = AssetImporter.GetAtPath($"{Ruta}/{nombre}{sufijo}.png") as TextureImporter;
        importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.sRGBTexture = srgb;
        importer.mipmapEnabled = true;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.filterMode = FilterMode.Trilinear;
        importer.anisoLevel = 8;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;
        importer.SaveAndReimport();
    }

    public static bool Conectar(Material material,string nombre,float relieve=1f)
    {
        var baseColor = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Ruta}/{nombre}.png");
        var normal = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Ruta}/{nombre} N.png");
        if (!baseColor || !normal) return false;
        material.SetTexture("_BaseMap",baseColor);
        material.SetTexture("_BumpMap",normal);
        material.SetFloat("_BumpScale",relieve);
        material.EnableKeyword("_NORMALMAP");
        var metálico = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Ruta}/{nombre} M.png");
        if (metálico)
        {
            material.SetTexture("_MetallicGlossMap",metálico);
            material.EnableKeyword("_METALLICSPECGLOSSMAP");
            material.SetFloat("_Smoothness",.78f);
        }
        return true;
    }
}
