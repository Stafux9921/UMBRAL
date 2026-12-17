using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;

public static partial class MontarPrologo
{
    sealed partial class MontarPrologoEscena
    {
        Material agua, motas, parpado, tiza, corcho, carmesi, hojas, lapiz;
        Transform miSilla;
        Light luzInicial;
        Material Efecto(string nombre)
        {
            string ruta=Recursos+"/Materiales/"+nombre+".mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if(!mat)
            {
                mat=new Material(Shader.Find("Umbral/"+nombre));
                AssetDatabase.CreateAsset(mat,ruta);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }
        void MaterialesAula()
        {
            agua=Efecto("Humedad");
            agua.SetTexture("_Piedra",piso.GetTexture("_BaseMap"));
            agua.SetTexture("_Grietas",pared.GetTexture("_BaseMap"));
            motas=Efecto("Polvo");
            parpado=Efecto("Parpados");
            tiza=Material("Pizarra de tiza","FFFFFF",.15f,textura:"Tiza",relieve:.38f);
            corcho=Material("Diario mural","FFFFFF",.21f,textura:"Diario mural",relieve:.48f);
            carmesi=Material("Encuadernación","B72E22",.42f,"951A0D",.31f,"Cuero",.46f);
            hojas=Material("Papel envejecido","D4B583",.14f,textura:"Estuco",relieve:.35f);
            lapiz=Material("Lápiz","C37A28",.33f);
        }
        void VentanalesSala()
        {
            var original=arquitectura;
            arquitectura=Grupo("Fachada del salón",original);
            MuroConVentanas(0,-3.8f,3.8f,1,-2.45f,-.04f,2.37f);
            arquitectura.SetPositionAndRotation(new(-6.2f,0,5),Quaternion.Euler(0,-90,0));
            arquitectura=original;
        }
        Transform Cartel(Transform padre,Vector3 pos,Vector2 tam,float giro, Material material)
        {
            var plano=GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(plano.GetComponent<Collider>());
            plano.name=material.name;
            plano.transform.SetParent(padre,false);
            plano.transform.SetLocalPositionAndRotation(pos,Quaternion.Euler(0,giro,0));
            plano.transform.localScale=new(tam.x,tam.y,1);
            plano.GetComponent<MeshRenderer>().sharedMaterial=material;
            return plano.transform;
        }
        void Taquilla(float z)
        {
            foreach(int lado in new[]{-1,1})
            {
                Caja("Reborde",arquitectura,new(1.825f,1.07f,z+lado*.38f),new(.026f,2.1f,.032f),carbón,false);
                for(int i=0;i<5;i++)
                {
                    float y=1.06f+lado*.71f+i*.039f;
                    Caja("Ventilación",arquitectura,new(1.825f,y,z),new(.02f,.023f,.39f),carbón,false);
                    Caja("Visera",arquitectura,new(1.81f,y+.01f,z),new(.033f,.011f,.393f),marco,false);
                }
            }
            Caja("Portaetiqueta",arquitectura,new(1.821f,1.56f,z),new(.019f,.072f,.2f),hojas,false);
            Caja("Cerradura",arquitectura,new(1.821f,1.02f,z+.14f),new(.04f,.19f,.1f),marco,false);
        }
        Transform Silla(float x,float z)
        {
            var silla=Grupo("Silla de aula",arquitectura);
            silla.localPosition=new(x,0,z);
            Caja("Asiento",silla,new(0,.455f,0),new(.416f,.042f,.44f),madera,false);
            Caja("Respaldo",silla,new(.203f,.824f,0),new(.038f,.184f,.46f),madera,false);
            for(int i=-1;i<=1;i+=2)
            {
                Caja("Pata delantera",silla,new(-.164f,.229f,i*.174f),new(.033f,.453f,.033f),marco,false);
                Caja("Tubo trasero",silla,new(.181f,.439f,i*.174f),new(.031f,.87f,.031f),marco,false);
                Caja("Travesaño",silla,new(.008f,.302f,i*.174f),new(.369f,.026f,.023f),marco,false);
                Caja("Remache",silla,new(.18f,.825f,i*.17f),new(.019f,.019f,.019f),marco,false);
            }
            return silla;
        }
        void MesaEscolar(float x,float z,float giro)
        {
            var mesa=Grupo("Pupitre de la sala",arquitectura);
            mesa.localPosition=new(x,0,z);
            mesa.localRotation=Quaternion.Euler(0,giro,0);
            Caja("Tabla de roble",mesa,new(0,.775f,0),new(.68f,.052f,1.16f),madera);
            Caja("Cajón",mesa,new(-.23f,.682f,0),new(.06f,.13f,1.04f),madera,false);
            Caja("Repisa",mesa,new(.04f,.622f,0),new(.54f,.032f,1.01f),madera,false);
            foreach(int i in new[]{-1,1})
            {
                Caja("Canto",mesa,new(0,.743f,.55f*i),new(.67f,.032f,.032f),marco,false);
                Caja("Viga",mesa,new(.02f,.38f,.495f*i),new(.54f,.032f,.032f),marco,false);
                for(int k=-1;k<=1;k+=2)
                {
                    Caja("Pata",mesa,new(.26f*k,.38f,.495f*i),new(.035f,.75f,.035f),marco,false);
                    Caja("Goma",mesa,new(.26f*k,.031f,.495f*i),new(.041f,.06f,.041f),carbón,false);
                }
            }
        }
        void SalaInicial()
        {
            Caja("Marco de la pizarra",arquitectura,new(-9.79f,1.59f,9.05f),new(.13f,1.67f,3.64f),madera);
            Cartel(arquitectura,new(-9.71f,1.59f,9.05f),new(3.54f,1.59f),-90,tiza);
            Cartel(arquitectura,new(-9.83f,1.72f,6.21f),new(1.53f,1.45f),-90,corcho);
            Caja("Bandeja de tizas",arquitectura,new(-9.668f,.78f,9.05f),new(.2f,.039f,3.6f),marco,false);
            Caja("Borrador",arquitectura,new(-9.638f,.845f,9.44f),new(.095f,.08f,.21f),madera,false);
            for(int i=0;i<4;i++)
                Caja("Tiza rota",arquitectura,new(-9.61f,.813f,8.13f+i*.09f),new(.026f,.024f,.06f),hojas,false);
            for(int i=0;i<3;i++)
            {
                float x=-7.72f+2.02f*i;
                for(int j=0;j<3;j++)
                {
                    float z=6.65f+j*2.35f;
                    if(j==1 && i>0) continue;
                    MesaEscolar(x,z,(i-j)*4);
                    var silla=Silla(x+.65f,z+(j-i)*.117f);
                    silla.localRotation=Quaternion.Euler(0,-14+i*8+j*12,0);
                    if(i!=j) Caja("Hoja suelta",arquitectura,new(x,.806f,z+.18f),new(.28f,.007f,.24f),hojas,false)
                        .localRotation=Quaternion.Euler(0,i*13-j*16,0);
                }
            }
            MesaEscolar(-5.7f,9,0);
            miSilla=Silla(-5.02f,9);
            miSilla.name="La silla del protagonista";
            Luz(new(-6.12f,2.8f,9.3f),7,1.05f);
            luzInicial=arquitectura.GetChild(arquitectura.childCount-1).GetComponent<Light>();
            Luz(new(-5.73f,1.29f,9.28f),1.83f,.65f,true,false);
            Luz(new(-8.27f,2.56f,8.47f),4.4f,1.38f,false,false);
            Caja("Puerta entreabierta",arquitectura,new(-3.01f,1.31f,10.04f),new(1.43f,2.6f,.077f),madera)
                .localRotation=Quaternion.Euler(0,-11,0);
            Caja("Manija de la puerta",arquitectura,new(-3.6f,1.03f,9.83f),new(.147f,.057f,.13f),marco,false);
            Cartel(arquitectura,new(-6.05f,1.76f,12.885f),new(2.33f,1.41f),0,corcho);
        }
        ObjetoInteractuable Cuaderno()
        {
            var t=Grupo("Cuaderno rojo",arquitectura);
            t.localPosition=new(-5.666f,.828f,9);
            t.localRotation=Quaternion.Euler(0,-8,0);
            var c=t.gameObject.AddComponent<BoxCollider>();
            c.isTrigger=true;
            c.size=new(.49f,.12f,.53f);
            var objeto=t.gameObject.AddComponent<ObjetoInteractuable>();
            objeto.mensajeAlMirar="[E]  Abrir el cuaderno";
            Caja("Lomo",t,new(0,0,-.147f),new(.398f,.047f,.025f),carmesi,false);
            Caja("Hojas",t,Vector3.zero,new(.383f,.035f,.29f),hojas,false);
            foreach(int s in new[]{-1,1}) Caja("Tapa",t,new(0,.022f*s,0),new(.402f,.009f,.3f),carmesi,false);
            // Coordenadas de las cuatro esquinas de la tapa en el recuerdo pintado.
            var tapa = Material("Tapa ilustrada","FCEFE4",.29f,"D18260",.25f);
            var imagen=AssetDatabase.LoadAssetAtPath<Texture2D>(Recursos+"/Recuerdos/Hoja7.png");
            tapa.SetTexture("_BaseMap",imagen);tapa.SetTexture("_EmissionMap",imagen);
            tapa.EnableKeyword("_NORMALMAP");tapa.SetTexture("_BumpMap",carmesi.GetTexture("_BumpMap"));
            tapa.SetFloat("_BumpScale",.33f);
            string ruta=TexturasUmbral.Ruta+"/Tapa.asset";
            var malla=AssetDatabase.LoadAssetAtPath<Mesh>(ruta);
            if(!malla) {malla=new Mesh();AssetDatabase.CreateAsset(malla,ruta);}
            malla.Clear();
            malla.vertices=new Vector3[]{new(-.2f,.027f,-.149f),new(-.2f,.027f,.149f),
                new(.2f,.027f,.149f),new(.2f,.027f,-.149f)};
            Vector2 UV(float u,float v)=>new(u/826,1-v/460);
            malla.uv=new[]{UV(181,53),UV(488,4),UV(627,337),UV(272,409)};
            malla.triangles=new[]{0,1,2,0,2,3};
            malla.RecalculateNormals();malla.RecalculateTangents();malla.RecalculateBounds();
            EditorUtility.SetDirty(malla);
            var cubierta=Grupo("Grabado de la escalera",t);
            cubierta.gameObject.AddComponent<MeshFilter>().sharedMesh=malla;
            cubierta.gameObject.AddComponent<MeshRenderer>().sharedMaterial=tapa;
            var l=Grupo("Lápiz olvidado",arquitectura);
            l.SetLocalPositionAndRotation(new(-5.68f,.81f,9.259f),Quaternion.Euler(0,-19,0));
            void Cilindro(float x,float largo,float ancho,Material mat)
            {
                var pieza=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pieza.transform.SetParent(l,false);
                pieza.transform.SetLocalPositionAndRotation(new(x,0,0),Quaternion.Euler(0,0,90));
                pieza.transform.localScale=new(ancho,largo*.5f,ancho);
                pieza.GetComponent<MeshRenderer>().sharedMaterial=mat;
                Object.DestroyImmediate(pieza.GetComponent<Collider>());
            }
            Cilindro(0,.178f,.014f,lapiz);
            Cilindro(.094f,.014f,.015f,marco);
            Cilindro(.106f,.011f,.014f,carmesi);
            for(int j=0;j<11;j++) Cilindro(-.09f-j*.0016f,.0017f,.014f-.0011f*j,j<8?hojas:carbón);
            return objeto;
        }
        void DetallesEscuela(PrologoUmbral juego)
        {
            var inicio=juego.gameObject.AddComponent<DespertarEnClase>();
            inicio.silla=miSilla;
            inicio.ventana=luzInicial;
            inicio.despertar=Clip("Despertar");
            inicio.parpado=parpado;
            juego.latido=Clip("Latido");
            arquitectura=Grupo("Huellas de la última clase");
            Cartel(arquitectura,new(-2.285f,1.78f,6.02f),new(1.97f,1.24f),-90,corcho);
            Cartel(arquitectura,new(-1.887f,1.77f,33.56f),new(1.92f,1.3f),-90,corcho);
            Cartel(arquitectura,new(6.2f,1.75f,45.88f),new(2.1f,1.32f),0,corcho);
            Cartel(arquitectura,new(16.87f,1.7f,24.5f),new(3.22f,1.56f),90,tiza);
            Cartel(arquitectura,new(-8.86f,1.65f,35.74f),new(1.58f,1.22f),-90,corcho);
            Cartel(arquitectura,new(6.7f,1.72f,31.876f),new(2.22f,1.36f),0,corcho);
            for(int i=0;i<2;i++)
            {
                float x=i==0?-16.53f:8.1f, z=i==0?24.5f:38.41f;
                var grupo=Grupo("Estantería",arquitectura);
                grupo.SetPositionAndRotation(new(x,0,z),Quaternion.Euler(0,i==0?0:-90,0));
                foreach(float lado in new[]{-1.68f,1.68f}) Caja("Costado",grupo,new(0,1.16f,lado),new(.47f,2.32f,.052f),madera);
                for(int fila=0;fila<6;fila++)
                {
                    Caja("Estante",grupo,new(0,.18f+fila*.414f,0),new(.44f,.041f,3.34f),madera,false);
                    if(fila==5)break;
                    for(int j=0;j<17;j++)
                    {
                        float h=.24f+.11f*Mathf.PerlinNoise(j*1.4f,fila*.66f);
                        var libro=Caja("Expediente",grupo,new(.028f,.204f+h*.5f,-1.57f+j*.19f),
                            new(.293f,h,.096f+(j%4)*.013f), (j+fila)%4==0?carmesi:(j%2==0?marco:hojas),false);
                        if(j%5==1)libro.localRotation=Quaternion.Euler(11,0,0);
                    }
                }
            }
            foreach(float lado in new[]{-1,1})
            {
                Luz(new(lado*4.5f,3.44f,24.2f),8,2.8f,false,false);
                for(int i=0;i<2;i++)
                {
                    float z=19.5f+i*9;
                    Caja("Guardapilar inferior",arquitectura,new(lado*4.4f,.095f,z),new(.77f,.184f,.77f),marco,false);
                    Caja("Franja de seguridad",arquitectura,new(lado*4.4f,.888f,z),new(.71f,.062f,.71f),tibio,false);
                }
                for(int i=0;i<5;i++)Caja("Listón de banca",arquitectura,new(lado*6.6f+i*.121f-.24f,.647f,24),new(.111f,.058f,3.45f),madera,false);
                Viga("Pasamanos de la escalera",new(lado*1.49f,.82f,53.52f),new(lado*1.49f,2.02f,57.49f),.069f,marco);
                for(int i=0;i<7;i++)
                    Caja("Balaustre",arquitectura,new(lado*1.49f,.55f+.16f*i,54+.52f*i),new(.045f,.88f,.045f),marco,false);
            }
            Luz(new(0,3.21f,25.65f),6.6f,4.1f,false,false);
            Luz(new(-.6f,2.42f,38.5f),5.8f,1.82f,false,false);
            Luz(new(0,2.42f,53),5.4f,1.05f,false,false);
            var rng=new System.Random(136);
            foreach(Vector3 centro in new Vector3[]{new(-6,0,9),new(0,0,8),new(0,0,23),new(0,0,37),new(-14,0,24),new(14,0,24),new(0,0,50)})
            {
                for(int i=0;i<9;i++)
                {
                    var p=centro+new Vector3((float)rng.NextDouble()*2.8f-1.4f,.008f+i*.0007f,(float)rng.NextDouble()*5.8f-2.9f);
                    Caja("Página arrancada",arquitectura,p,new(.21f,.003f,.288f),i%3==1?tibio:hojas,false)
                        .localRotation=Quaternion.Euler(0,rng.Next(180),0);
                }
                Polvo(centro+Vector3.up*1.65f);
            }
        }
        void Polvo(Vector3 pos)
        {
            var go=Grupo("Polvo en suspensión",arquitectura).gameObject;
            go.transform.localPosition=pos;
            var ps=go.AddComponent<ParticleSystem>();
            ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var m=ps.main;
            m.loop=true;m.prewarm=true;m.startLifetime=11;
            m.startSpeed=.026f;m.startSize=new ParticleSystem.MinMaxCurve(.004f,.026f);
            m.startColor=new Color(.86f,.89f,1,.67f);
            var forma=ps.shape;
            forma.shapeType=ParticleSystemShapeType.Box;forma.scale=new(6.2f,2.57f,7.3f);
            var em=ps.emission;em.rateOverTime=23;
            var ruido=ps.noise;ruido.enabled=true;ruido.strength=.065f;ruido.frequency=.35f;ruido.scrollSpeed=.12f;
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=motas;
        }
    }
}
