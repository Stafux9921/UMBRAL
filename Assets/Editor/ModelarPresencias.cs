using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public sealed class ModelarPresencias
{
    const string Ruta=TexturasUmbral.Ruta;
    const string Banco=Ruta+"/Anatomía de las sombras.asset";
    readonly Dictionary<string,Mesh> mallas=new();
    readonly Material piel, metal, tendon, diente, hueco, ojo;
    readonly System.Random azar;
    readonly bool grande;
    readonly string prefijo;
    float R(float a,float b)=>Lerp(a,b,(float)azar.NextDouble());

    public static void Crear(Transform cuerpo,bool guardia)
    {
        var forma=new ModelarPresencias(guardia);
        forma.Cuerpo(cuerpo);
        forma.Rostro(cuerpo);
    }

    ModelarPresencias(bool guardia)
    {
        grande=guardia;
        prefijo=grande?"Vigilante · ":"Inspectoría · ";
        azar=new System.Random(grande?504:306);
        foreach(var obj in AssetDatabase.LoadAllAssetsAtPath(Banco))
            if(obj is Mesh m) mallas[m.name]=m;
        piel=Superficie("Piel empapada","Brea",new(.69f,.73f,.81f),.79f,.16f,.55f);
        metal=Superficie("Armadura rota","Chapa",new(.68f,.71f,.79f),.68f,.47f,.63f);
        tendon=Superficie("Nervios","Filamentos",new(.68f,.65f,.67f),.63f,.24f,.63f);
        diente=Superficie("Dientes astillados","Esmalte",new(.63f,.61f,.54f),.64f,.14f,.49f);
        diente.EnableKeyword("_EMISSION");
        diente.SetTexture("_EmissionMap",diente.GetTexture("_BaseMap"));
        diente.SetColor("_EmissionColor",new Color(.091f,.104f,.118f));
        diente.globalIlluminationFlags=MaterialGlobalIlluminationFlags.BakedEmissive;
        hueco=Superficie("Cavidad","Brea",new(.032f,.026f,.036f),.1f,0,.3f);
        ojo=Superficie("Pupila velada","Esmalte",new(.75f,.83f,.93f),.92f,.21f,.29f);
        ojo.SetColor("_EmissionColor",new Color(.46f,.56f,.73f)*1.06f);
        ojo.EnableKeyword("_EMISSION");
        ojo.globalIlluminationFlags=MaterialGlobalIlluminationFlags.BakedEmissive;
    }

    static Material Superficie(string nombre,string mapa,Color color,float brillo,float hierro,float relieve)
    {
        string ruta=Ruta+"/"+nombre+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,ruta);}
        if(!TexturasUmbral.Conectar(mat,mapa,relieve)) throw new System.IO.FileNotFoundException(mapa);
        mat.SetColor("_BaseColor",color);mat.SetFloat("_Smoothness",brillo);mat.SetFloat("_Metallic",hierro);
        EditorUtility.SetDirty(mat);
        return mat;
    }
    static Transform Eje(Transform padre,string nombre,Vector3 p)
    {
        var t=new GameObject(nombre).transform;
        t.SetParent(padre,false);t.localPosition=p;return t;
    }

    // Las superficies se agrupan por articulación y material. El número de dientes,
    // costillas o cables no aumenta el número de objetos en movimiento.
    sealed class Forma
    {
        readonly List<Vector3> vertices=new();
        readonly List<Vector2> uv=new();
        readonly List<int> caras=new();
        readonly List<Vector3> puntos=new();
        readonly List<float> radios=new();
        readonly int lados;
        public Forma(int n=10){lados=n;}
        void Anillo(Vector3 p,Vector3 x,Vector3 y,float radio,float distancia,float irregular,bool unir)
        {
            int inicio=vertices.Count;
            for(int k=0;k<=lados;k++)
            {
                float a=2*PI*k/lados;
                Vector3 n=x*Cos(a)+y*Sin(a);
                Vector3 v=p+n*radio;
                float grano=PerlinNoise(30+v.x*12+v.z*6,40+v.y*13+v.z*9);
                vertices.Add(v+n*(radio*irregular*(grano-.5f)));
                uv.Add(new Vector2((float)k/lados,distancia*2.4f));
                if(!unir||k==lados) continue;
                int j=inicio+k,b=j-lados-1;
                caras.Add(b);caras.Add(b+1);caras.Add(j);
                caras.Add(j);caras.Add(b+1);caras.Add(j+1);
            }
        }
        public void Bulbo(Vector3 centro,Vector3 radio,float giro=0,float irregular=.16f)
        {
            var q=Quaternion.Euler(0,0,giro);
            int franjas=Max(7,lados*2/3);
            for(int k=0;k<=franjas;k++)
            {
                float t=(float)k/franjas, a=(t-.5f)*PI;
                Anillo(centro+q*(Vector3.up*radio.y*Sin(a)),q*Vector3.right*radio.x,
                    q*Vector3.back*radio.z,Max(.001f,Cos(a)),t*.47f,irregular,k!=0);
            }
        }
        public void Hilo(float r,float punta,params Vector3[] guia)
        {
            puntos.Clear();radios.Clear();
            int pasos=guia.Length==2?4:5;
            for(int k=0;k<guia.Length-1;k++)
            {
                Vector3 a=guia[Max(k-1,0)],b=guia[k],c=guia[k+1],d=guia[Min(k+2,guia.Length-1)];
                for(int j=0;j<pasos;j++)
                {
                    float u=(float)j/pasos;
                    puntos.Add(.5f*(2*b+(-a+c)*u+(2*a-5*b+4*c-d)*u*u+(-a+3*b-3*c+d)*(u*u*u)));
                    radios.Add(Lerp(r,punta,(k+u)/(guia.Length-1)));
                }
            }
            puntos.Add(guia[^1]);radios.Add(punta);
            Vector3 baseX=Vector3.zero;
            float arco=0;
            for(int k=0;k<puntos.Count;k++)
            {
                Vector3 eje=(puntos[Min(k+1,puntos.Count-1)]-puntos[Max(k-1,0)]).normalized;
                if(k==0) baseX=Abs(eje.z)>.86f?Vector3.right:Vector3.forward;
                else arco+=Vector3.Distance(puntos[k],puntos[k-1]);
                baseX=Vector3.ProjectOnPlane(baseX,eje).normalized;
                if(baseX.sqrMagnitude<.1f)baseX=Vector3.Cross(eje,Vector3.up).normalized;
                Anillo(puntos[k],baseX,Vector3.Cross(eje,baseX),radios[k],arco,.19f,k!=0);
            }
        }
        public Mesh Volcar(Mesh m)
        {
            m.Clear();
            m.indexFormat=vertices.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16;
            m.SetVertices(vertices);m.SetUVs(0,uv);m.SetTriangles(caras,0);
            m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();return m;
        }
    }
    void Fijar(Transform padre,string nombre,Material mat,Forma forma)
    {
        string id=prefijo+nombre;
        if(!mallas.TryGetValue(id,out Mesh m))
        {
            m=new Mesh{name=id};
            if(AssetDatabase.LoadMainAssetAtPath(Banco))AssetDatabase.AddObjectToAsset(m,Banco);
            else AssetDatabase.CreateAsset(m,Banco);
            mallas[id]=m;
        }
        var t=Eje(padre,nombre,Vector3.zero);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=forma.Volcar(m);
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
        EditorUtility.SetDirty(m);
    }

    void Rostro(Transform raiz)
    {
        var cabeza=Eje(raiz,grande?"Capucha encorvada":"Rostro inclinado",
            grande?new(.056f,2.33f,.32f):new(-.033f,2.30f,.115f));
        cabeza.localRotation=Quaternion.Euler(grande?7:4,grande?4:-8,grande?-9:22);
        cabeza.localScale=grande?new Vector3(1.15f,1.03f,1.14f):new(.88f,1.07f,1);
        var hueso=new Forma(24); var placa=new Forma(16);var orbitas=new Forma(20);
        var pupilas=new Forma(16);var encia=new Forma(12);var dientes=new Forma(9);
        var nervios=new Forma(7);
        hueso.Bulbo(new(0,.11f,-.037f),new(.225f,.243f,.192f),-6,.36f);
        hueso.Bulbo(new(.01f,.17f,.068f),new(.195f,.151f,.15f),-5,.34f);
        orbitas.Bulbo(new(0,-.122f,.116f),new(.162f,.181f,.086f));
        placa.Bulbo(new(-.03f,.22f,.052f),new(.203f,.145f,.166f),-23,.31f);
        hueso.Bulbo(new(0,-.015f,.182f),new(.129f,.052f,.073f),5,.22f);
        encia.Hilo(.023f,.028f,new(-.163f,-.033f,.152f),new(-.08f,-.045f,.235f),new(.02f,-.054f,.247f),new(.117f,-.025f,.215f),new(.15f,-.022f,.141f));
        var mandibula=Eje(cabeza,"Mandíbula",new(0,-.055f,.024f));
        var inferior=new Forma(14);
        var astillas=new Forma(10);
        inferior.Hilo(.037f,.038f,new(-.176f,-.019f,.041f),new(-.13f,-.123f,.15f),
          new(-.061f,-.162f,.203f),new(.046f,-.157f,.218f),new(.125f,-.12f,.158f),new(.178f,-.01f,.068f));
        inferior.Bulbo(new(0,-.173f,.165f),new(.108f,.037f,.068f),11,.35f);
        for(int s=-1;s<=1;s+=2)
        {
            float v=s>0?.008f:-.006f;
            hueso.Bulbo(new(s*.164f,.018f,.09f),new(.073f,.089f,.097f),-14*s,.24f);
            placa.Hilo(.034f,.017f,new(s*.199f,.015f,.029f),new(s*.166f,-.04f,.136f),new(s*.147f,-.121f,.144f));
            placa.Bulbo(new(s*.185f,-.03f,.074f),new(.049f,.054f,.055f));
            orbitas.Bulbo(new(s*.089f,.087f+v,.177f),new(.082f,.065f,.059f),s*11);
            // Órbitas sin fondo. Un solo destello desplazado en la más delgada.
            if(grande || s<0)
            {
                pupilas.Bulbo(new(s*.087f,.078f+v,.237f),new(.0062f,grande?.008f:.016f,.004f),-14);
                pupilas.Bulbo(new(s*.085f+.009f,.092f+v,.237f),new(.0028f,.003f,.002f));
            }
            hueso.Hilo(.026f,.038f,new(.007f*s,.123f,.201f),new(.12f*s,.16f+v,.203f),
                new(.19f*s,.133f,.136f),new(.203f*s,.058f,.101f));
            placa.Hilo(.022f,.009f,new(.035f*s,.037f,.211f),new(.115f*s,.024f,.196f),new(.187f*s,.059f,.143f));
            orbitas.Bulbo(new(s*.022f,.005f,.247f),new(.013f,.023f,.008f),s*25);
            for(int k=0;k<9;k++)
            {
                float x=s*R(.143f,.204f);
                nervios.Hilo(R(.002f,.009f),.0006f,new(x,.056f,R(.03f,.125f)),new(x*.95f,-.09f,.146f),
                  new(x+R(-.033f,.033f),R(-.49f,-.186f),R(.099f,.196f)));
            }
            if(grande)
            {
                float alto=s<0?.61f:.394f;
                placa.Hilo(.029f,.011f,new(.11f*s,.224f,-.116f),new(.162f*s,.335f,-.107f),
                    new(.295f*s,alto-.064f,-.166f),new(.266f*s,alto,-.17f),new(.155f*s,alto-.04f,-.143f),new(.11f*s,.311f,-.105f));
                nervios.Hilo(.015f,.004f,new(.124f*s,.28f,-.11f),new(.247f*s,alto-.025f,-.155f),new(.226f*s,alto-.187f,-.046f));
            }
            else
            {
                for(int k=0;k<9;k++)
                {
                    float x=R(.125f,.203f)*s;
                    nervios.Hilo(R(.006f,.015f),.001f,new(x*.65f,.26f,-.04f),new(x,.19f,.10f),
                       new(x*1.18f,-.04f,.08f),new(x*1.23f,-R(.27f,.65f),-.013f));
                }
            }
        }
        for(int k=0;k<15;k++)
        {
            float x=(k-7)*.0188f,z=.256f-x*x*3.37f, y=-.048f+x*x;
            float largo=R(.045f,.082f)+(Abs(k-7)==5?.034f:0);
            if(k!=4 && k!=12) dientes.Hilo(.012f,.0008f,new(x,y,z),new(x,y-largo*.52f,z+.008f),new(x*1.04f+R(-.005f,.005f),y-largo,z-.007f));
            float b=-.15f+.039f*Abs(x)/.14f;
            float l=R(.026f,.067f);
            if(k!=9)astillas.Hilo(.011f,.001f,new(x,b,z-.049f),new(x,b+l*.68f,z-.042f),new(x*.95f,b+l,z-.048f));
            if(k%3==0)nervios.Hilo(.0018f,.0006f,new(x,y,z),new(x-.004f,-.124f,z-.017f),new(x,-.22f,z-.049f));
        }
        Fijar(cabeza,"Cráneo hundido",piel,hueso);
        Fijar(cabeza,"Caja craneal",metal,placa);
        Fijar(cabeza,"Cuencas y garganta",hueco,orbitas);
        Fijar(cabeza,"Luz en la retina",ojo,pupilas);
        Fijar(cabeza,"Maxilar",tendon,encia);
        Fijar(cabeza,"Incisivos",diente,dientes);
        Fijar(cabeza,"Fibras rotas",tendon,nervios);
        Fijar(mandibula,"Mandíbula partida",metal,inferior);
        Fijar(mandibula,"Esquirlas",diente,astillas);
    }

    void Cuerpo(Transform raiz)
    {
        var pecho=new Forma(22);var quilla=new Forma(14);var cables=new Forma(8);
        float ancho=grande?.52f:.26f;
        float alto=grande?2.19f:1.93f;
        float grueso=grande?.29f:.155f;
        pecho.Bulbo(new(0,alto-.28f,-.074f),new(ancho,.49f,grueso),-6,.34f);
        pecho.Bulbo(new(0,1.18f,-.02f),new(ancho*.69f,.224f,grueso*.73f),5,.29f);
        pecho.Hilo(ancho*.46f,ancho*.54f,new(0,1.12f,0),new(.01f,1.53f,-.077f),new(0,1.81f,0));
        pecho.Hilo(grande?.174f:.084f,grande?.164f:.069f,new(0,alto-.11f,-.08f),new(0,alto+.07f,0),
            grande?new(.07f,2.39f,.29f):new(-.03f,2.33f,.11f));
        for(int n=0;n<8;n++)
        {
            float y=1.25f+.116f*n;
            quilla.Bulbo(new(0,y,grande?-.276f:-.185f),new(.072f,.058f,.09f),n%2==0?6:-5);
        }
        for(int s=-1;s<=1;s+=2)
        {
            string lado=s<0?" izquierda":" derecha";
            float x=grande?.715f:.239f;
            float a=grande?1:.58f;
            float dz=grande?.26f:.138f;
            float h=grande?.81f:.72f;
            if(s>0) h+=.06f;
            var brazo=new Forma(16);var junta=new Forma(14);var nudos=new Forma(7);
            var mano=new Forma(12);var garra=new Forma(9);
            var pierna=new Forma(18);var pie=new Forma(16); var rodilla=new Forma(12);
            float piernaX=grande?.22f:.12f;
            float e=grande?.91f:.334f;
            float m=grande?.86f:.31f;
            float hombro=grande?2.1f:1.91f;
            float codo=grande?1.39f:1.33f;
            Vector3 hombroP=new(x*s,hombro,-.08f);
            Vector3 codoP=new(e*s,codo,-.061f);
            Vector3 manoP=new(m*s,h,dz);
            pecho.Hilo(ancho*.34f,ancho*.31f,new(0,alto,-.01f),new(s*x*.62f,alto+.045f,-.125f),hombroP);
            quilla.Bulbo(hombroP,new(.255f*a,.238f*a,.239f*a),s*19,.32f);
            quilla.Hilo(.065f*a,.028f*a,hombroP,new(s*x*.62f,alto+.015f,grueso*.65f),new(.03f*s,alto-.177f,grueso*.96f));
            for(int j=0;j<7;j++)
            {
                float y=alto-.12f-j*.102f;
                float w=ancho*(1.06f-j*.053f);
                float r=grande?.039f:.023f;
                quilla.Hilo(r*1.3f,r*.57f,new(w*s*.42f,y,-grueso),new(w*s,y-.02f,-.035f),
                   new(w*s*.74f,y-.056f,grueso*.8f),new(w*.33f*s,y-.109f,grueso*.96f),
                   new(s*R(.016f,.061f),y-.135f,grueso*.95f));
            }
            for(int k=0;k<14;k++)
            {
                float l=R(.056f,ancho);
                cables.Hilo(R(.005f,.016f),.003f,new(s*l,alto-.18f,.061f),new(l*s*.69f,1.51f,grueso*R(.51f,.88f)),
                    new(l*s*.92f,1.21f,.13f),new(s*l*.72f,R(.67f,1.16f),R(-.069f,.11f)));
                cables.Hilo(.012f,.006f,new(.053f*s,2.28f,.04f),new(.08f*s,alto+.037f,.125f),new(s*l,alto-.37f,grueso*.9f));
            }
            brazo.Hilo(.162f*a,.086f*a,hombroP,Vector3.Lerp(hombroP,codoP,.55f)+Vector3.forward*.046f,codoP);
            brazo.Hilo(.109f*a,.046f*a,codoP,Vector3.Lerp(codoP,manoP,.4f)+Vector3.right*s*.047f,manoP);
            junta.Bulbo(codoP,new(.128f*a,.14f*a,.141f*a),s*17,.18f);
            junta.Bulbo(manoP,new(.081f*a,.079f*a,.079f*a));
            for(int j=0;j<5;j++)
            {
                float f=j/6f;
                Vector3 v=Vector3.Lerp(hombroP,codoP,f+.085f);
                junta.Bulbo(v,new(.182f*a*(1-f*.62f),.047f*a,.18f*a*(1-f*.62f)),s*(15+j*3));
            }
            for(int j=0;j<11;j++)
            {
                float l=R(-.136f,.136f)*a;
                nudos.Hilo(R(.006f,.017f)*a,.004f,hombroP+new Vector3(l,0,.147f*a),
                    codoP+new Vector3(l*1.2f,.08f,.119f*a),manoP+new Vector3(l*.63f,.18f,.026f),manoP);
                if(j<4)nudos.Hilo(.013f*a,.003f,hombroP+Vector3.up*.101f*a,
                    new(e*s+s*.057f,alto-.29f,.07f),new(s*(e+.11f*a),R(.87f,1.74f),R(-.15f,.06f)));
            }
            mano.Bulbo(manoP+new Vector3(.007f*s,-.097f,.019f),new(.094f*a,.144f,.072f*a),s*6,.28f);
            for(int j=0;j<5;j++)
            {
                float u=(j-2)*.043f*a;
                float largo=.245f-.047f*Abs(j-2)+R(-.033f,.029f);
                Vector3 p=manoP+new Vector3(u,-.17f,.02f);
                Vector3 final=p+new Vector3(u*.49f,-largo,.095f);
                mano.Hilo(.026f*a,.013f*a,p,p+new Vector3(u*.24f,-largo*.61f,.008f),final);
                garra.Hilo(.014f*a,.0004f,final,final+new Vector3(-.013f*s,-.034f,.032f),final+new Vector3(-.033f*s,-.039f,.071f));
                mano.Bulbo(p,new(.029f*a,.032f,.031f*a));
            }
            var basePierna=new Vector3(s*piernaX,grande?1.18f:1.05f,0);
            var tobillo=new Vector3(s*(grande?.28f:.117f),.126f,.06f);
            var rotula=new Vector3(s*(grande?.285f:.149f),.601f,.048f);
            pierna.Hilo(.196f*a,.118f*a,basePierna,rotula);
            pierna.Hilo(.113f*a,.072f*a,rotula,tobillo);
            rodilla.Bulbo(rotula,new(.139f*a,.155f*a,.129f*a));
            for(int j=0;j<5;j++)
            {
                Vector3 v=Vector3.Lerp(rotula,tobillo,.17f+j*.137f);
                rodilla.Bulbo(v,new((.127f-j*.009f)*a,.026f,(.128f-j*.01f)*a),-j*3*s);
            }
            pie.Bulbo(new(tobillo.x,.087f,.11f),new(.145f*a,.085f,.206f*a));
            for(int j=0;j<4;j++)
            {
                float l=(j-1.5f)*.063f*a;
                pie.Hilo(.042f*a,.002f,new(tobillo.x+l,.084f,.147f),new(tobillo.x+l,.052f,.174f+.108f*a),new(tobillo.x+l*1.45f,.011f,.19f+.142f*a));
            }
            Fijar(raiz,"Muslo"+lado,piel,pierna);
            Fijar(raiz,"Muslo articulado"+lado,metal,rodilla);
            Fijar(raiz,"Bota"+lado,metal,pie);
            Fijar(raiz,"Brazo"+lado,piel,brazo);
            Fijar(raiz,"Brazo cables"+lado,tendon,nudos);
            Fijar(raiz,"Brazo anillos"+lado,metal,junta);
            Fijar(raiz,"Dedos"+lado,piel,mano);
            Fijar(raiz,"Dedos garras"+lado,metal,garra);
            var jirones=new Forma(8);
            int cantidad=grande?10:38;
            for(int k=0;k<cantidad;k++)
            {
                float l=R(.01f,1.15f);
                float fondo=R(-.188f,.18f);
                float largo=grande?R(.51f,1.09f):R(.19f,.74f);
                jirones.Hilo(grande?.014f:.032f,R(.001f,.009f),new(s*l*ancho*.48f,1.59f,fondo*.63f),
                   new(s*l*ancho*.76f,1.11f,fondo),new(s*l*ancho*.96f,largo+.12f,fondo+.029f),
                   new(s*l*ancho*1.02f,largo,fondo+.045f));
            }
            Fijar(raiz,"Faldón"+lado,tendon,jirones);
        }
        Fijar(raiz,"Tronco",piel,pecho);
        Fijar(raiz,"Costillas",metal,quilla);
        Fijar(raiz,"Fibras del tórax",tendon,cables);
    }
}
