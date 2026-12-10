using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class PavimentoUmbral
{
    readonly Dictionary<string,Mesh> mallas = new();
    const string Banco = TexturasUmbral.Ruta + "/Geometría de la escuela.asset";

    public PavimentoUmbral()
    {
        foreach(Object asset in AssetDatabase.LoadAllAssetsAtPath(Banco))
            if(asset is Mesh malla) mallas[malla.name] = malla;
    }

    Mesh Preparar(string nombre)
    {
        if(mallas.TryGetValue(nombre,out Mesh malla)) return malla;
        malla = new Mesh { name = nombre };
        if(AssetDatabase.LoadMainAssetAtPath(Banco)) AssetDatabase.AddObjectToAsset(malla,Banco);
        else AssetDatabase.CreateAsset(malla,Banco);
        mallas.Add(nombre,malla);
        return malla;
    }

    public Mesh Caja(Mesh baseCaja,Vector3 tamaño)
    {
        string nombre = Formattable(tamaño);
        if(mallas.TryGetValue(nombre,out Mesh previa) && previa.vertexCount > 0) return previa;
        var malla = Preparar(nombre);
        var vértices = baseCaja.vertices;
        var normales = baseCaja.normals;
        var uv = new Vector2[vértices.Length];
        for(int i=0;i<vértices.Length;i++)
        {
            Vector3 n = normales[i];
            Vector3 v = Vector3.Scale(vértices[i],tamaño);
            uv[i] = Mathf.Abs(n.x) > .5f ? new Vector2(v.z,v.y) : Mathf.Abs(n.y) > .5f ?
                new Vector2(v.x,v.z) : new Vector2(v.x,v.y);
            uv[i] *= .77f;
        }
        malla.vertices = vértices; malla.normals = normales; malla.uv = uv; malla.triangles = baseCaja.triangles;
        malla.RecalculateTangents(); malla.RecalculateBounds();
        EditorUtility.SetDirty(malla);
        return malla;
    }

    static string Formattable(Vector3 t) => System.FormattableString.Invariant($"Caja UV · {t.x:0.###} × {t.y:0.###} × {t.z:0.###}");

    public void ColocarBaldosas(Transform grupo,float x,float z,float ancho,float largo,Material material)
    {
        const float pitch = .73f;
        float izq = x - ancho / 2, der = x + ancho / 2;
        float inicio = z - largo / 2, fin = z + largo / 2;
        var rng = new System.Random(Mathf.RoundToInt(263+x*17+z*37));
        var vértices = new List<Vector3>();
        var uv = new List<Vector2>();
        var tris = new List<int>();
        for(float cx = Mathf.Floor(izq/pitch)*pitch;cx < der-.001f;cx+=pitch)
        for(float cz = Mathf.Floor(inicio/pitch)*pitch;cz < fin-.001f;cz+=pitch)
        {
            float x0=Mathf.Max(cx,izq), x1=Mathf.Min(cx+pitch,der);
            float z0=Mathf.Max(cz,inicio), z1=Mathf.Min(cz+pitch,fin);
            int giro=rng.Next(4);
            const float altura=.002f;
            Quad(new Vector3(x0,altura,z0),new Vector3(x0,altura,z1),
                 new Vector3(x1,altura,z1),new Vector3(x1,altura,z0));

            void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d)
            {
                int start = vértices.Count;
                vértices.Add(a); vértices.Add(b); vértices.Add(c); vértices.Add(d);
                AgregarUv(a); AgregarUv(b); AgregarUv(c); AgregarUv(d);
                tris.Add(start); tris.Add(start+1); tris.Add(start+2);
                tris.Add(start); tris.Add(start+2); tris.Add(start+3);
            }
            void AgregarUv(Vector3 p)
            {
                float u=(p.x-cx)/pitch, v=(p.z-cz)/pitch;
                uv.Add(giro switch { 1 => new Vector2(v,1-u), 2 => new Vector2(1-u,1-v),
                                     3 => new Vector2(1-v,u), _ => new Vector2(u,v) });
            }
        }
        string nombre=System.FormattableString.Invariant($"Pavimento · {x:0.##}, {z:0.##}");
        var malla = Preparar(nombre);
        malla.Clear(); malla.SetVertices(vértices); malla.SetUVs(0,uv); malla.SetTriangles(tris,0);
        malla.RecalculateNormals(); malla.RecalculateTangents(); malla.RecalculateBounds();
        EditorUtility.SetDirty(malla);
        var piso=new GameObject("Baldosas de pizarra y mortero");
        piso.transform.SetParent(grupo,false);
        piso.AddComponent<MeshFilter>().sharedMesh=malla;
        var renderer=piso.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=material;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
    }
}
