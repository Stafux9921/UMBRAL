using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class ModelarPresencias
{
    const string Ruta = TexturasUmbral.Ruta;
    const string Banco = Ruta + "/Geometría y vestuario.asset";
    static readonly Vector2[] Octógono = {
        new(-.32f,.5f), new(.32f,.5f), new(.5f,.29f), new(.5f,-.29f),
        new(.32f,-.5f), new(-.32f,-.5f), new(-.5f,-.29f), new(-.5f,.29f)
    };

    public static void Crear(Transform cuerpo, bool guardia)
    {
        var modelador = new Modelador(guardia ? "Hall" : "Inspectoría");
        if (guardia) modelador.Guardia(cuerpo);
        else modelador.Inspector(cuerpo);
    }

    readonly struct Corte
    {
        public readonly Vector3 centro;
        public readonly float ancho, fondo, caída;
        public Corte(float x,float y,float z,float ancho,float fondo,float caída=0)
        { centro = new Vector3(x,y,z); this.ancho=ancho; this.fondo=fondo; this.caída=caída; }

        public Vector3 Vértice(int i)
        {
            Vector2 p = Octógono[i];
            return centro + new Vector3(p.x*ancho, p.x*caída, p.y*fondo);
        }
    }

    sealed class Modelador
    {
        readonly string prefijo;
        readonly Material basalto, borde, cara, cuero, lana, paño, fibra, iris;
        readonly Dictionary<string,Mesh> guardadas = new();

        public Modelador(string prefijo)
        {
            this.prefijo = prefijo;
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(Banco))
                if (asset is Mesh malla) guardadas[malla.name] = malla;
            basalto = Material("Basalto", "Basalto", new(.84f,.90f,1), .28f, 1.2f);
            borde = Material("Aristas minerales", "Basalto", new(1,1.06f,1.16f), .38f, 1.5f);
            cara = Material("Hueco del rostro", "Paño", new(.075f,.085f,.103f), .08f, .62f);
            cuero = Material("Cuero erosionado", "Cuero", new(.70f,.73f,.78f), .34f, .82f);
            lana = Material("Lana húmeda", "Lana", new(1.02f,1.03f,1.055f), .23f, 1.28f);
            paño = Material("Paño de solapa", "Paño", new(.88f,.91f,1), .19f, .85f);
            fibra = Material("Canto del abrigo", "Lana", new(.48f,.52f,.58f), .25f, .92f);
            iris = Material("Reflejo en los ojos", null, new(.47f,.52f,.58f), .45f, 0);
            iris.SetColor("_EmissionColor",new Color(.53f,.66f,.84f)*1.82f);
            iris.EnableKeyword("_EMISSION");
            iris.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            EditorUtility.SetDirty(iris);
        }

        public void Guardia(Transform cuerpo)
        {
            Volumen(cuerpo,"Tórax encorvado",basalto,
                new(0,1.05f,.035f,.58f,.37f),new(-.025f,1.40f,-.005f,.66f,.52f,-.15f),
                new(-.015f,1.87f,.01f,.94f,.62f,-.18f),new(.025f,2.16f,-.07f,1.55f,.73f,.19f),
                new(.10f,2.39f,-.13f,1.16f,.63f,.16f),new(.12f,2.53f,-.04f,.55f,.44f,.13f));
            Panel(cuerpo,"Pliegue diagonal",borde,new(-.65f,2.26f,.22f),new(-.32f,2.49f,.17f),new(.04f,2.34f,.25f),new(-.30f,1.64f,.279f));
            Panel(cuerpo,"Placa del pecho",basalto,new(.15f,1.93f,.30f),new(.70f,2.23f,.204f),new(.41f,2.39f,.20f),new(.02f,2.25f,.34f));

            foreach (int lado in new[]{-1,1})
            {
                string s = lado < 0 ? " izquierda" : " derecha";
                float delta = lado == 1 ? .045f : 0;
                Volumen(cuerpo,"Muslo y pantorrilla"+s,basalto,
                    new(lado*.27f,.13f,.04f,.27f,.30f),new(lado*.25f,.43f,-.02f,.29f,.35f,.19f*lado),
                    new(lado*.26f,.70f,.06f,.32f,.37f,.095f*lado),new(lado*.22f,.91f,.025f,.31f,.36f,-.11f*lado),
                    new(lado*.205f,1.29f,.02f,.43f,.46f,.05f*lado));
                Bota(cuerpo,"Bota"+s,lado*.28f,.009f,.33f,.51f);
                Volumen(cuerpo,"Hombro quebrado"+s,borde,
                    new(lado*.59f,1.90f+delta,-.10f,.32f,.48f),new(lado*.80f,2.17f+delta,-.10f,.43f,.60f,-.24f*lado),
                    new(lado*.69f,2.37f+delta,-.12f,.46f,.48f,-.35f*lado),new(lado*.49f,2.48f,-.11f,.36f,.28f,-.22f*lado));
                Volumen(cuerpo,"Brazo largo"+s,basalto,
                    new(lado*.87f,.78f+delta,.23f,.16f,.18f),new(lado*.93f,1.03f+delta,.105f,.22f,.26f,.13f*lado),
                    new(lado*.79f,1.32f,-.09f,.20f,.28f,-.23f*lado),new(lado*.73f,1.61f,-.12f,.26f,.27f,.13f*lado),
                    new(lado*.67f,1.94f,-.09f,.32f,.37f,-.12f*lado),new(lado*.72f,2.13f,-.085f,.34f,.41f));
                Mano(cuerpo,"Dedos del guardia"+s,lado*.865f,.83f+delta,.26f,.17f,lado,1.05f);
            }

            var cabeza = Grupo(cuerpo,"Capucha encorvada",new(.115f,2.46f,.21f),Quaternion.Euler(12,5,-10));
            Volumen(cabeza,"Cráneo cubierto",basalto,new(0,-.29f,.008f,.27f,.32f),new(-.025f,-.035f,-.017f,.47f,.43f,-.19f),
                    new(-.015f,.26f,-.045f,.46f,.39f,.18f),new(.016f,.37f,-.069f,.29f,.26f,.14f));
            Rostro(cabeza,"Capucha de pizarra",borde,true);
        }

        public void Inspector(Transform cuerpo)
        {
            Volumen(cuerpo,"Cuerpo bajo el abrigo",paño,new(0,.69f,-.015f,.38f,.23f),new(.02f,1.23f,0,.35f,.25f),
                    new(-.02f,1.75f,0,.53f,.32f,-.15f),new(-.026f,1.94f,-.015f,.50f,.26f,.11f),new(0,2.09f,-.03f,.25f,.22f));
            Volumen(cuerpo,"Abrigo hasta las rodillas",lana,new(0,.40f,-.036f,.64f,.40f,.16f),new(-.025f,.76f,-.016f,.58f,.35f,.05f),
                    new(.005f,1.25f,-.01f,.41f,.31f,-.06f),new(-.023f,1.63f,.006f,.46f,.35f,-.10f),
                    new(-.020f,1.92f,-.022f,.58f,.30f,-.12f),new(-.008f,2.02f,-.023f,.33f,.25f,-.13f));
            Panel(cuerpo,"Abertura del abrigo",cara,new(-.057f,1.65f,.183f),new(.080f,1.35f,.159f),new(.07f,.40f,.161f),new(-.080f,.40f,.169f));
            Panel(cuerpo,"Faldón izquierdo",lana,new(-.025f,1.30f,.166f),new(-.18f,1.25f,.150f),new(-.29f,.37f,.132f),new(-.072f,.31f,.172f));
            Panel(cuerpo,"Faldón derecho",lana,new(.040f,1.29f,.171f),new(.21f,1.16f,.137f),new(.297f,.43f,.115f),new(.093f,.38f,.175f));
            Panel(cuerpo,"Solapa izquierda",paño,new(-.07f,2.03f,.16f),new(-.282f,1.87f,.178f),new(-.145f,1.77f,.244f),new(.008f,1.44f,.212f));
            Panel(cuerpo,"Solapa derecha",fibra,new(.101f,2.057f,.124f),new(.229f,1.94f,.162f),new(.176f,1.765f,.235f),new(-.015f,1.477f,.201f));
            for(int i=0;i<4;i++)
                Caja(cuerpo,"Botón " + (i+1),fibra,new(.072f,.92f+i*.151f,.17f),new(.038f,.036f,.03f),Quaternion.Euler(0,17,8));

            foreach (int lado in new[]{-1,1})
            {
                float delta = lado == 1 ? .087f : 0;
                string s = lado < 0 ? " izquierdo" : " derecho";
                Volumen(cuerpo,"Pantalón"+s,paño,new(lado*.117f,.12f,.014f,.103f,.117f),new(lado*.121f,.48f,-.02f,.124f,.13f,.17f*lado),
                        new(lado*.13f,.79f,0,.17f,.18f),new(lado*.13f,1.15f,-.02f,.18f,.20f));
                Bota(cuerpo,"Zapato"+s,lado*.117f,.009f,.15f,.30f);
                Volumen(cuerpo,"Manga"+s,lana,new(lado*.302f,.73f+delta,.13f,.145f,.23f,.16f*lado),
                        new(lado*.34f,1.15f+delta,.07f,.118f,.17f,-.21f*lado),new(lado*.29f,1.44f,-.07f,.147f,.20f,.20f*lado),
                        new(lado*.27f,1.76f,-.025f,.213f,.235f),new(lado*.205f,1.96f,-.01f,.235f,.255f,-.15f*lado));
                Volumen(cuerpo,"Puño"+s,fibra,new(lado*.305f,.695f+delta,.131f,.139f,.204f,.13f*lado),
                        new(lado*.292f,.774f+delta,.131f,.154f,.24f,.10f*lado));
                Mano(cuerpo,"Dedos del inspector"+s,lado*.314f,.733f+delta,.139f,.105f,lado,.89f);
            }
            Volumen(cuerpo,"Cuello inclinado",cara,new(-.065f,1.95f,-.02f,.15f,.16f),new(.055f,2.30f,.026f,.115f,.14f,.20f));
            var cabeza = Grupo(cuerpo,"Rostro inclinado",new(.025f,2.39f,.084f),Quaternion.Euler(8,-12,23));
            Volumen(cabeza,"Máscara de la figura",cuero,new(.02f,-.34f,.035f,.08f,.13f),new(-.03f,-.19f,.03f,.29f,.25f,.19f),
                    new(-.01f,.04f,.018f,.37f,.32f,-.20f),new(0,.24f,-.055f,.28f,.25f,-.27f),new(.033f,.355f,-.036f,.11f,.13f,-.20f));
            Rostro(cabeza,"Sombras de la máscara",cuero,false);
        }

        void Rostro(Transform padre,string nombre,Material capucha,bool doble)
        {
            Vector3 a = new(-.20f,.27f,.133f), b = new(.18f,.275f,.126f);
            Vector3 c = new(.165f,-.056f,.155f), d = new(.020f,-.28f,.115f), e = new(-.18f,-.073f,.162f);
            Vector3 ai = new(-.133f,.19f,.205f), bi = new(.112f,.18f,.204f), ci = new(.113f,-.038f,.209f);
            Vector3 di = new(.015f,-.20f,.162f), ei = new(-.122f,-.062f,.212f);
            Panel(padre,nombre+" · frente",capucha,ai,bi,b,a);
            Panel(padre,nombre+" · flanco izq.",capucha,e,ei,ai,a);
            Panel(padre,nombre+" · flanco der.",capucha,bi,ci,c,b);
            Panel(padre,nombre+" · mentón",capucha,e,d,c,ci,di,ei);
            Panel(padre,"Vacío del rostro",cara,ei,di,ci,bi,ai);
            if (doble)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    float x=.048f*s;
                    Panel(padre,s<0?"Ojo izquierdo":"Ojo derecho",iris,
                        new(x-.0135f*s,.05f,.218f),new(x-.003f*s,.057f,.218f),
                        new(x+.014f*s,.059f,.218f),new(x+.004f*s,.049f,.218f),
                        new(x-.004f*s,.048f,.218f));
                }
            }
            else Panel(padre,"Rendija irregular",iris,new(-.048f,.04f,.222f),new(.014f,.013f,.222f),
                new(.078f,-.029f,.222f),new(.012f,.001f,.222f));
        }

        void Bota(Transform padre,string nombre,float x,float y,float ancho,float fondo) =>
            Volumen(padre,nombre,cuero,new(x,y,.105f,ancho,fondo),new(x,y+.075f,.11f,ancho*.94f,fondo*.96f),
                    new(x,y+.15f,.043f,ancho*.72f,fondo*.56f));

        void Mano(Transform padre,string nombre,float x,float y,float z,float ancho,int lado,float largo)
        {
            Volumen(padre,nombre+" · palma",cuero,new(x,y-.13f*largo,z+.027f,ancho*.82f,.104f,.11f*lado),
                    new(x,y-.045f,z,ancho,.108f,.15f*lado),new(x-lado*.008f,y+.036f,z-.016f,ancho*.73f,.09f));
            for (int i=0;i<4;i++)
            {
                float separación = (i-1.5f)*ancho*.23f;
                float longitud = largo*(.18f - Mathf.Abs(i-1.55f)*.041f);
                float x1=x+separación;
                Volumen(padre,nombre+" · falange "+i,cuero,new(x1-lado*.014f,y-.13f*largo-longitud,z+.10f,ancho*.122f,.027f),
                    new(x1,y-.14f*largo-longitud*.65f,z+.064f,ancho*.19f,.043f,.15f*lado),
                    new(x1,y-.113f*largo,z+.024f,ancho*.19f,.048f));
            }
            Volumen(padre,nombre+" · pulgar",cuero,new(x-lado*ancho*.54f,y-.179f*largo,z+.09f,ancho*.15f,.033f),
                    new(x-lado*ancho*.63f,y-.103f*largo,z+.056f,ancho*.28f,.055f),new(x-lado*ancho*.35f,y-.043f,z,ancho*.31f,.074f));
        }

        void Volumen(Transform padre,string nombre,Material material,params Corte[] cortes)
        {
            var m = new Triángulos();
            for (int i=0;i<8;i++)
            {
                int j = (i+1)%8;
                m.Añadir(cortes[0].centro,cortes[0].Vértice(j),cortes[0].Vértice(i));
                Corte superior=cortes[^1];
                m.Añadir(superior.centro,superior.Vértice(i),superior.Vértice(j));
                for(int anillo=0;anillo<cortes.Length-1;anillo++)
                {
                    Corte abajo=cortes[anillo], arriba=cortes[anillo+1];
                    m.Añadir(abajo.Vértice(i),abajo.Vértice(j),arriba.Vértice(j));
                    m.Añadir(abajo.Vértice(i),arriba.Vértice(j),arriba.Vértice(i));
                }
            }
            Colocar(padre,nombre,material,m);
        }

        void Panel(Transform padre,string nombre,Material material,params Vector3[] borde)
        {
            var m = new Triángulos();
            for(int i=1;i<borde.Length-1;i++)
            {
                m.Añadir(borde[0],borde[i],borde[i+1]);
                m.Añadir(borde[0],borde[i+1],borde[i]);
            }
            Colocar(padre,nombre,material,m);
        }

        void Colocar(Transform padre,string nombre,Material material,Triángulos datos)
        {
            var objeto = Grupo(padre,nombre,Vector3.zero,Quaternion.identity).gameObject;
            string mallaNombre = prefijo + " · " + nombre;
            if (!guardadas.TryGetValue(mallaNombre,out Mesh malla))
            {
                malla = new Mesh { name = mallaNombre };
                if (AssetDatabase.LoadMainAssetAtPath(Banco)) AssetDatabase.AddObjectToAsset(malla,Banco);
                else AssetDatabase.CreateAsset(malla,Banco);
                guardadas.Add(mallaNombre,malla);
            }
            datos.Volcar(malla);
            EditorUtility.SetDirty(malla);
            objeto.AddComponent<MeshFilter>().sharedMesh = malla;
            objeto.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        static void Caja(Transform padre,string nombre,Material mat,Vector3 pos,Vector3 tamaño,Quaternion rot)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = nombre;
            go.transform.SetParent(padre,false);
            go.transform.SetLocalPositionAndRotation(pos,rot);
            go.transform.localScale=tamaño;
            go.GetComponent<MeshRenderer>().sharedMaterial=mat;
            Object.DestroyImmediate(go.GetComponent<Collider>());
        }
    }

    sealed class Triángulos
    {
        readonly List<Vector3> vértices = new();
        readonly List<Vector2> uv = new();
        readonly List<int> índices = new();

        public void Añadir(Vector3 a,Vector3 b,Vector3 c)
        {
            Vector3 n=Vector3.Cross(b-a,c-a);
            int eje = Mathf.Abs(n.x)>Mathf.Abs(n.z) ? 0 : 2;
            if(Mathf.Abs(n.y)>Mathf.Max(Mathf.Abs(n.x),Mathf.Abs(n.z))) eje=1;
            Agregar(a,eje); Agregar(b,eje); Agregar(c,eje);
        }

        void Agregar(Vector3 p,int eje)
        {
            índices.Add(vértices.Count); vértices.Add(p);
            uv.Add((eje==0 ? new Vector2(p.z,p.y) : eje==1 ? new Vector2(p.x,p.z) : new Vector2(p.x,p.y))*1.65f);
        }

        public void Volcar(Mesh malla)
        {
            malla.Clear();
            malla.SetVertices(vértices); malla.SetUVs(0,uv); malla.SetTriangles(índices,0);
            malla.RecalculateNormals(); malla.RecalculateTangents(); malla.RecalculateBounds();
        }
    }

    static Transform Grupo(Transform padre,string nombre,Vector3 pos,Quaternion rot)
    {
        var t=new GameObject(nombre).transform;
        t.SetParent(padre,false); t.SetLocalPositionAndRotation(pos,rot);
        return t;
    }

    static Material Material(string nombre,string textura,Color color,float brillo,float relieve)
    {
        string ruta = $"{Ruta}/{nombre}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if(!m)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m,ruta);
        }
        m.SetColor("_BaseColor",color); m.SetFloat("_Smoothness",brillo);
        if(textura != null) TexturasUmbral.Conectar(m,textura,relieve);
        EditorUtility.SetDirty(m);
        return m;
    }
}
