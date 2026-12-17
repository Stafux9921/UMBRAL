using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static partial class MontarPrologo
{
    const string Escena = "Assets/Scenes/PrologoUmbral.unity";
    const string Recursos = "Assets/Prologo";

    [MenuItem("Umbral/Abrir o montar prólogo")]
    public static void AbrirOMontar()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (File.Exists(Escena)) EditorSceneManager.OpenScene(Escena);
        else Montar();
    }

    public static void Montar()
    {
        if (File.Exists(Escena)) { EditorSceneManager.OpenScene(Escena); return; }
        new MontarPrologoEscena().Crear();
    }

    public static void ActualizarEscenario()
    {
        var actual = EditorSceneManager.GetActiveScene();
        if (actual.path != Escena || actual.isDirty)
            throw new System.InvalidOperationException("Abre el prólogo y guarda los cambios antes de reconstruir su escenario.");
        new MontarPrologoEscena().Crear();
    }

    public static VolumeProfile PrepararPerfil()
    {
        string ruta = Recursos + "/Atmósfera.asset";
        var perfil = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ruta);
        if (!perfil)
        {
            perfil = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(perfil, ruta);
        }
        perfil.components.RemoveAll(componente => !componente);
        Componente<Tonemapping>(perfil).mode.Override(TonemappingMode.ACES);
        Componente<Vignette>(perfil).intensity.Override(.24f);
        var correccion = Componente<ColorAdjustments>(perfil);
        correccion.saturation.Override(-12); correccion.postExposure.Override(.42f);
        correccion.contrast.Override(6);
        var halo = Componente<Bloom>(perfil);
        halo.threshold.Override(.72f); halo.intensity.Override(.44f);
        halo.scatter.Override(.75f); halo.highQualityFiltering.Override(true);
        var grano=Componente<FilmGrain>(perfil);
        grano.type.Override(FilmGrainLookup.Medium1);
        grano.intensity.Override(.19f); grano.response.Override(.71f);
        Componente<Vignette>(perfil).smoothness.Override(.39f);
        EditorUtility.SetDirty(perfil);
        AssetDatabase.SaveAssets();
        return perfil;
    }

    static T Componente<T>(VolumeProfile perfil) where T : VolumeComponent
    {
        if (!perfil.TryGet(out T componente)) componente = perfil.Add<T>();
        if (!AssetDatabase.Contains(componente)) AssetDatabase.AddObjectToAsset(componente, perfil);
        EditorUtility.SetDirty(componente);
        return componente;
    }

    sealed partial class MontarPrologoEscena
    {
        Material pared, piso, marco, vidrio, madera, carbón, foco, azulejo, papel, tibio, cielorraso, junta;
        PavimentoUmbral superficies;
        Transform arquitectura, utilería;

        public void Crear()
        {
            Directory.CreateDirectory(Recursos + "/Materiales");
            Directory.CreateDirectory(TexturasUmbral.Ruta);
            AssetDatabase.Refresh();
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            superficies = new PavimentoUmbral();
            pared = Material("Enlucido ceniza", "B4B7B7", .23f, textura: "Estuco", relieve: .88f);
            pared.SetTextureScale("_BaseMap",new Vector2(.43f,.43f));
            azulejo = Material("Zócalo escuela", "4A6463", .35f, textura: "Estuco", relieve: .69f);
            azulejo.SetTextureScale("_BaseMap",new Vector2(.52f,.52f));
            piso = Material("Baldosa húmeda", "939695", .54f, textura: "Pizarra", relieve: .91f);
            marco = Material("Acero gastado", "9FA8AD", .32f, textura: "Acero", relieve: 1.1f);
            cielorraso = Material("Placa del cielorraso", "999C9C", .16f, textura:"Hormigón", relieve:.9f);
            junta = Material("Mortero de juntas", "54575B", .13f, textura: "Hormigón", relieve: .4f);
            vidrio = Material("Vidrio opaco", "A6B3BD", .53f, "91ADC4", 1.85f, textura:"Vidrio", relieve: .6f);
            vidrio.SetTexture("_EmissionMap",vidrio.GetTexture("_BaseMap"));
            EditorUtility.SetDirty(vidrio);
            madera = Material("Madera escolar", "CCBDAE", .39f, textura:"Roble", relieve:.52f);
            carbón = Material("Carbón", "131822", .12f);
            foco = Material("Fluorescente", "97A4AA", .28f, "C7D8E5", 2.8f);
            tibio = Material("Recuerdo cálido", "958068", .25f);
            papel = Material("Papel recordado", "D6AA72", .33f, "CFA46B", .48f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.235f, .259f, .281f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.151f, .18f, .206f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = .069f;
            MaterialesAula();

            arquitectura = Grupo("01  Pasillo Oeste y sala inicial");
            Piso(0, 7.5f, 4.8f, 17);
            Piso(-6.2f, 9, 7.6f, 8);
            MuroConVentanas(-2.4f, -1, 7.75f, 1, .95f,3.47f); MuroConVentanas(-2.4f, 10.25f, 16, 1, 14.10f);
            MuroX(2.4f, -1, 16); MuroZ(-1, -2.4f, 2.4f);
            MuroX(-10, 5, 13); MuroZ(13, -10, -2.4f);
            VentanalesSala();
            Luz(new(0, 2.85f, 2), 6, 0.75f); Luz(new(0, 2.85f, 8), 7, 1.25f); Luz(new(0, 2.85f, 14), 8, .95f);
            for (int z = 2; z <= 12; z += 2)
            {
                Caja("Casillero", arquitectura, new(2.09f, 1.07f, z), new(.51f, 2.12f, .82f), marco);
                Taquilla(z);
                Caja("Manilla", arquitectura, new(1.80f, 1.02f, z+.14f), new(.063f, .09f, .035f), carbón, false);
            }
            Luz(new(-2.74f,.64f,9.1f), 4.25f, 1.6f, true, false);
            NotaDePaso("Circular de portería", new(1.817f, 1.28f, 4.07f), 90,
                "PORTERÍA · ÚLTIMO TURNO\n\nAl oír el timbre, dejar la sala 01 entreabierta. Si alguien pregunta por el cuaderno rojo, las hojas sueltas quedaron en la biblioteca, la sala 02 e Inspectoría.");
            Letrero("SALA  01", new(-2.3f, 2.57f, 9), 270);
            SalaInicial();
            var entrada = Cuaderno();
            var bloqueoHall = Reja("Reja del hall",15.8f,4.75f);

            arquitectura = Grupo("02  Hall central y salas");
            Piso(0, 24, 22, 16, false); Piso(-14, 24.5f, 6, 11); Piso(14, 24.5f, 6, 11);
            CubiertaHall();
            MuroZ(16, -11, -2.4f); MuroZ(16, 2.4f, 11);
            MuroZ(32, -11, -2); MuroZ(32, 2, 11);
            foreach (int lado in new[] { -1, 1 })
            {
                MuroConVentanas(lado * 11, 16, 22.5f, -lado, 17.72f);
                MuroConVentanas(lado * 11, 25.5f, 32, -lado, 30.9f);
                MuroX(lado * 17, 19, 30);
                MuroZ(19, Mathf.Min(lado * 11, lado * 17), Mathf.Max(lado * 11, lado * 17));
                MuroZ(30, Mathf.Min(lado * 11, lado * 17), Mathf.Max(lado * 11, lado * 17));
                Luz(new(lado * 14, 2.7f, 24), 9, 1.35f, lado == -1, false);
                foreach (float z in new[] { 19.5f, 28.5f })
                {
                    Caja("Pilar de hormigón", arquitectura, new(lado * 4.4f, 2.16f, z), new(.66f, 4.32f, .65f), pared);
                    Caja("Guardapilar", arquitectura, new(lado * 4.4f, .43f, z), new(.687f, .86f, .677f), azulejo, false);
                    Caja("Capitel", arquitectura, new(lado * 4.4f, 3.94f, z), new(.82f,.20f,.81f), pared, false);
                }
                Caja("Banca", arquitectura, new(lado * 6.6f, .31f, 24), new(.57f, .62f, 3.4f), madera);
                Pupitre(lado * 14, 21.2f); Pupitre(lado * 15, 27.7f);
            }
            Letrero("PATIO TECHADO", new(0, 2.59f, 16.42f), 0);
            Letrero("BIBLIOTECA", new(-10.92f, 2.55f, 24), 270);
            Letrero("SALA  02", new(10.92f, 2.55f, 24), 90);
            Luz(new(0, 3.68f, 22), 13, 3.15f); Luz(new(0, 3.68f, 28), 13, 2.75f);
            var bibliotecaA = Fragmento("Fragmento de biblioteca A", new(-14, .88f, 21.2f));
            var bibliotecaB = Fragmento("Fragmento de biblioteca B", new(-15, .88f, 27.7f));
            var salaA = Fragmento("Fragmento de sala A", new(14, .88f, 21.2f));
            var salaB = Fragmento("Fragmento de sala B", new(15, .88f, 27.7f));
            NotaDePaso("Aviso del patio", new(-8f,1.55f,31.89f), 0,
                "AVISO A LOS CURSOS\n\nDurante el recreo, eviten el patio techado si el inspector está haciendo la ronda. Si lo oyen detenerse, esperen a que vuelva a caminar.");
            var sucesoA = Caja("Hoja suspendida", arquitectura, new(-14, 1.8f, 25.8f), new(.37f, .02f, .54f), tibio, false);
            sucesoA.localRotation = Quaternion.Euler(22, 24, -28);
            var sucesoB = Silla(16.15f,25.2f);
            sucesoB.name="Silla suspendida";
            sucesoB.localPosition+=Vector3.up*1.3f;
            sucesoB.localRotation = Quaternion.Euler(34, 22, 30);

            arquitectura = Grupo("03  Inspectoría y Dirección");
            Piso(0, 39, 4, 14); Piso(-5.5f, 37, 7, 6); Piso(6, 42, 8, 8);
            MuroX(-2, 32, 35.25f); MuroConVentanas(-2, 37.75f, 46, 1, 42.25f,44.72f);
            MuroConVentanas(2, 32, 40.75f, -1, 34.15f,36.56f); MuroX(2, 43.25f, 46);
            MuroX(-9, 34, 40); MuroZ(34, -9, -2); MuroZ(40, -9, -2);
            MuroX(10, 38, 46); MuroZ(38, 2, 10); MuroZ(46, 2, 10);
            Letrero("INSPECTORÍA", new(-1.89f, 2.53f, 36.5f), 270);
            Letrero("DIRECCIÓN", new(1.89f, 2.53f, 42), 90);
            Luz(new(0, 2.81f, 36), 7, 1.37f); Luz(new(0, 2.81f, 42), 7, .8f);
            Luz(new(-5.9f, 2.81f, 36), 8, 1.13f, false, false);
            Pupitre(-6.05f, 37.7f);
            var inspector = Fragmento("Fragmento de Inspectoría", new(-6.05f, .88f, 37.7f));
            NotaDePaso("Parte de Inspectoría", new(-8.88f,1.46f,37.35f), -90,
                "INSPECTORÍA · REGISTRO DE RONDA\n\nSe oyen pasos hacia Dirección aunque su puerta lleva cerrada toda la tarde. Anotar cualquier cambio en la luz de la oficina.");
            var oficinaBase = arquitectura;
            var oscura = Grupo("Dirección deteriorada", oficinaBase);
            arquitectura = oscura;
            Pupitre(7.6f, 43.35f); Luz(new(7.5f, 2.56f, 43.4f), 6, 1.7f, true, false);
            var restaurada = Grupo("Dirección restaurada", oficinaBase);
            arquitectura = restaurada;
            Caja("Alfombra", restaurada, new(6, .008f, 42), new(7.7f, .012f, 7.7f), tibio, false);
            Pupitre(7.6f, 43.35f); Luz(new(7, 2.65f, 42), 11, 5.3f, true, false);
            for (int i = 0; i < 6; i++) Caja("Luz de persiana", restaurada, new(9.84f, .91f + i * .27f, 42.8f), new(.08f, .09f, 3.1f), foco, false);
            restaurada.gameObject.SetActive(false);
            arquitectura = oficinaBase;
            var recuerdo = Fragmento("Nota al dorso de la fotografía", new(7.6f, .88f, 43.35f));
            var mesa = Fragmento("Lugar de resonancia", new(7.6f, .88f, 43.35f), "[E] Combinar habilidades");
            mesa.repetible = true;
            mesa.gameObject.SetActive(false);

            arquitectura = Grupo("04  Escalera y cierre");
            Piso(0, 52.5f, 4, 13);
            MuroX(-2, 46, 59); MuroX(2, 46, 59); MuroZ(59, -2, 2);
            Luz(new(0, 2.8f, 50), 8, 1.45f); Luz(new(0, 2.8f, 57), 6, .8f, true, false);
            var bloqueoSalida = Reja("Reja hacia la escalera",46.15f,3.95f);
            for (int i = 0; i < 7; i++) Caja("Peldaño", arquitectura, new(0, .08f * (i + 1), 54 + i * .52f), new(3.1f, .16f * (i + 1), .52f), piso);
            Letrero("ESCALERA", new(0, 2.63f, 58.7f), 0);
            NotaDePaso("Nota arrugada junto a la escalera", new(-1.88f,1.55f,49.4f), -90,
                "SI TODAVÍA ESTÁS AQUÍ\n\nSube despacio. Se alcanza a oír el patio desde el primer descanso.");
            var salida = Fragmento("El umbral", new(0, 2.12f, 58.55f), "[E] Escuchar al otro lado");
            foreach(var malla in salida.GetComponentsInChildren<MeshRenderer>()) malla.enabled=false;
            Caja("Puerta al descanso",arquitectura,new(0,1.81f,58.826f),new(1.96f,1.59f,.071f),madera,false);
            Caja("Rendija bajo la puerta",arquitectura,new(0,1.132f,58.771f),new(1.91f,.029f,.021f),foco,false);
            Caja("Tirador",arquitectura,new(.74f,1.91f,58.72f),new(.206f,.043f,.089f),marco,false);
            salida.repetible = true;
            salida.transform.localScale = new Vector3(1.3f, 1.8f, .08f);

            utilería = Grupo("Presencias y puntos seguros");
            var hall = Presencia("Vigilante del hall", new(-2.75f, 0, 24), true, new[] { new Vector3(-4, 0, 22), new Vector3(4, 0, 22), new Vector3(4, 0, 27), new Vector3(-4, 0, 27) });
            var oficinas = Presencia("Figura de Inspectoría", new(.95f, 0, 38), false, new[] { new Vector3(.95f, 0, 34), new Vector3(.95f, 0, 39.5f), new Vector3(.95f, 0, 44.5f), new Vector3(-.8f, 0, 41) });
            var pl = Grupo("Jugador");
            pl.position = new Vector3(-4.65f, .02f, 9);
            pl.rotation = Quaternion.Euler(0,-90,0);
            var ctl = pl.gameObject.AddComponent<CharacterController>();
            ctl.radius = .29f; ctl.height = 1.75f; ctl.center = new Vector3(0, .88f, 0); ctl.stepOffset = .27f;
            var cámara = Grupo("Main Camera", pl);
            cámara.localPosition = new Vector3(0, 1.61f, 0);
            cámara.tag = "MainCamera";
            var vista = cámara.gameObject.AddComponent<Camera>();
            vista.clearFlags = CameraClearFlags.SolidColor; vista.backgroundColor = RenderSettings.fogColor;
            vista.nearClipPlane = .028f; vista.fieldOfView = 70;
            vista.allowHDR = true;
            vista.GetUniversalAdditionalCameraData().antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            cámara.gameObject.AddComponent<ReflejoUmbral>();
            vista.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            cámara.gameObject.AddComponent<AudioListener>();
            var jugador = pl.gameObject.AddComponent<JugadorPrimeraPersona>();
            jugador.camaraJugador = cámara; jugador.velocidad = 2.9f; jugador.velocidadCorrer = 4.5f;
            var cordura = pl.gameObject.AddComponent<SistemaCordura>();
            var hud = pl.gameObject.AddComponent<HUDJuego>();
            hud.fuente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");

            var director = Grupo("Prólogo").gameObject.AddComponent<PrologoUmbral>();
            director.jugador = jugador; director.hud = hud; director.cordura = cordura;
            director.fragmentos = new[] { entrada, bibliotecaA, bibliotecaB, salaA, salaB, inspector };
            director.recuerdo = recuerdo; director.mesaFusion = mesa; director.salida = salida;
            director.presencias = new[] { hall, oficinas };
            director.pasoHall = bloqueoHall; director.pasoEscalera = bloqueoSalida;
            director.oficinaOscura = oscura.gameObject; director.oficinaRestaurada = restaurada.gameObject;
            director.sucesos = new[] { sucesoA.gameObject, sucesoB.gameObject };
            director.relato = new[] {
                Momento(new(-4.6f,0,9), 3f, "Alguien borró mi nombre del cuaderno. Ni siquiera puedo recordarlo."),
                Momento(new(0,0,8.9f), 3.5f, "¿Cuánto tiempo dormí? Hay años de polvo en los casilleros.", true),
                Momento(new(0,0,14), 2.7f, "La última vez que la vi, iba hacia Dirección."),
                Momento(new(0,0,18.1f), 3.8f, "Hay algo en el patio techado. Escucha cómo arrastra los pies."),
                Momento(new(0,0,34.4f), 3.5f, "Inspectoría. Al otro lado del vidrio, alguien dejó de moverse."),
                Momento(new(5,0,42.1f), 3.2f, "Reconoces la oficina, aunque no recuerdas haber entrado nunca."),
                Momento(new(0,0,51.9f), 3.3f, "Los pasos se quedaron atrás. Ahora parece que alguien te llama.")
            };
            director.puntosSeguros = new[] { Punto("Inicio", pl.position,-90), Punto("Entrada al hall", new(0,.05f,17.5f)),
                Punto("Sector administrativo", new(0,.05f,32.7f)), Punto("Refugio Dirección", new(5.1f,.05f,42.1f), -90) };
            director.ilustraciones = Enumerable.Range(0, 7).Select(i => AssetDatabase.LoadAssetAtPath<Texture2D>(Recursos + "/Recuerdos/Hoja" + i + ".png")).ToArray();
            DetallesEscuela(director);
            director.sonidosMemoria = Enumerable.Range(0, 7).Select(i => Clip("Memoria" + i)).ToArray();
            director.campana = Clip("Campana"); director.vozFinal = Clip("VozFinal");
            director.ambiente = director.gameObject.AddComponent<AudioSource>();
            director.ambiente.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Musica/AmbienteTerror.ogg");
            director.ambiente.loop = true; director.ambiente.volume = .38f;
            director.sonido = director.gameObject.AddComponent<AudioSource>(); director.sonido.playOnAwake = false;
            director.luzPulso = Grupo("Pulso de Curiosidad").gameObject.AddComponent<Light>();
            director.luzPulso.type = LightType.Point; director.luzPulso.color = new Color(1,.68f,.33f);
            director.luzPulso.range = 3; director.luzPulso.intensity = 0;

            director.volumen = Grupo("Percepción").gameObject.AddComponent<Volume>();
            director.volumen.isGlobal = true; director.volumen.sharedProfile = PrepararPerfil();

            EditorSceneManager.SaveScene(escena, Escena);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Escena, true) }
                .Concat(EditorBuildSettings.scenes.Where(s => s.path != Escena)).ToArray();
            AssetDatabase.SaveAssets();
        }

        void Piso(float x, float z, float ancho, float fondo, bool techo = true)
        {
            var losa = Caja("Losa y mortero", arquitectura, new(x, -.13f, z), new(ancho, .24f, fondo), junta);
            losa.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
            superficies.ColocarBaldosas(arquitectura,x,z,ancho,fondo,piso);
            losa.gameObject.layer=4;
            var baldosas=arquitectura.GetChild(arquitectura.childCount-1);
            baldosas.gameObject.layer=4;
            var charco=Grupo("Humedad entre juntas",baldosas);
            charco.gameObject.layer=4;
            charco.localPosition=new(0,.001f,0);
            charco.gameObject.AddComponent<MeshFilter>().sharedMesh=baldosas.GetComponent<MeshFilter>().sharedMesh;
            var superficie=charco.gameObject.AddComponent<MeshRenderer>();
            superficie.sharedMaterial=agua;
            superficie.shadowCastingMode=ShadowCastingMode.Off;
            if (!techo) return;
            Caja("Losa superior", arquitectura, new(x, 3.23f, z), new(ancho, .27f, fondo), cielorraso);
            for (float d = -fondo/2 + .6f; d < fondo/2; d += 1.22f)
                Caja("Perfil transversal del cielo", arquitectura, new(x,3.086f,z+d), new(ancho,.047f,.033f), marco,false);
            for (float d = -ancho/2 + .63f; d < ancho/2; d += 1.22f)
                Caja("Perfil longitudinal del cielo", arquitectura, new(x+d,3.071f,z), new(.032f,.045f,fondo), marco,false);
            Caja("Canalización del cielo", arquitectura, new(x+ancho*.36f,3.02f,z), new(.048f,.063f,fondo-.15f), carbón,false);
            Caja("Retorno de canalización", arquitectura, new(x+ancho*.36f+.11f,3.026f,z), new(.031f,.052f,fondo-.15f), marco,false);
        }

        void CubiertaHall()
        {
            var anterior = arquitectura;
            arquitectura = Grupo("Cubierta a dos aguas y cerchas", anterior);
            for(int lado=-1;lado<=1;lado+=2)
            {
                var cubierta = Caja("Faldón de cubierta", arquitectura, new(lado*5.53f,4.94f,24), new(11.2f,.20f,16.12f), cielorraso);
                cubierta.localRotation = Quaternion.Euler(0,0,-lado*7.1f);
                Caja("Dintel alto longitudinal", arquitectura, new(lado*11,3.69f,24), new(.22f,1.21f,16.08f), pared);
                for(float x = 1; x <= 11; x+=1.26f)
                {
                    float y=5.55f-x*.1245f;
                    Caja("Correa de acero",arquitectura,new(lado*x,y,24),new(.073f,.113f,15.94f),marco,false);
                }
            }
            foreach(float z in new[]{16f,32f})
            {
                Caja("Viga de cierre",arquitectura,new(0,3.71f,z),new(22,1.23f,.206f),pared);
                for(int i=-10;i<=10;i++)
                {
                    float altura=1.29f-Mathf.Abs(i)*.122f;
                    Caja("Remate del hastial",arquitectura,new(i,4.31f+altura*.5f,z),new(1.03f,altura,.208f),cielorraso);
                }
            }
            for(float z=17.2f;z<31.5f;z+=2.96f)
            {
                Viga("Tirante inferior",new(-10.86f,4.16f,z),new(10.86f,4.16f,z),.115f,marco);
                Viga("Par de techo",new(-10.86f,4.16f,z),new(0,5.50f,z),.13f,marco);
                Viga("Par de techo",new(0,5.50f,z),new(10.86f,4.16f,z),.13f,marco);
                for(int lado=-1;lado<=1;lado+=2)
                {
                    Viga("Diagonal de cercha",new(lado*2.2f,4.16f,z),new(lado*4.95f,4.88f,z),.068f,marco);
                    Viga("Diagonal de cercha",new(lado*6.3f,4.16f,z),new(lado*8.40f,4.45f,z),.068f,marco);
                    Viga("Montante de cercha",new(lado*4.90f,4.16f,z),new(lado*4.90f,4.9f,z),.079f,marco);
                }
                Viga("Montante central",new(0,4.16f,z),new(0,5.50f,z),.085f,marco);
            }
            arquitectura = anterior;
        }

        void Viga(string nombre,Vector3 a,Vector3 b,float ancho,Material material)
        {
            var tirante = Caja(nombre,arquitectura,(a+b)/2,new(ancho,Vector3.Distance(a,b),ancho),material,false);
            tirante.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
        }

        GameObject Reja(string nombre,float z,float ancho)
        {
            var reja = Grupo(nombre,arquitectura);
            reja.localPosition = new Vector3(0,0,z);
            var collider = reja.gameObject.AddComponent<BoxCollider>();
            collider.center = Vector3.up*1.49f;
            collider.size = new Vector3(ancho,2.98f,.17f);
            for(float x=-ancho*.5f+.09f;x<ancho*.5f-.051f;x+=.174f)
                Caja("Barrote oxidado",reja,new(x,1.49f,0),new(.034f,2.9f,.044f),marco,false);
            foreach(float y in new[]{.065f,1.12f,2.09f,2.945f})
                Caja("Solera de hierro",reja,new(0,y,.006f),new(ancho,.067f,.086f),marco,false);
            foreach(float x in new[]{-ancho*.5f+.037f,0,ancho*.5f-.037f})
                Caja("Montante de la reja",reja,new(x,1.49f,.004f),new(.081f,2.98f,.114f),marco,false);
            return reja.gameObject;
        }

        void MuroX(float x, float a, float b) => Muro(new(x, 1.55f, (a+b)/2), new(.18f, 3.1f, b-a));
        void MuroZ(float z, float a, float b) => Muro(new((a+b)/2, 1.55f, z), new(b-a, 3.1f, .18f));

        void Muro(Vector3 centro, Vector3 tamaño)
        {
            Caja("Muro", arquitectura, centro, tamaño, pared);
            Caja("Zócalo", arquitectura, new(centro.x,.49f,centro.z), new(tamaño.x+.025f,.98f,tamaño.z+.025f), azulejo, false);
            Caja("Perfil superior", arquitectura, new(centro.x,.99f,centro.z), new(tamaño.x+.052f,.044f,tamaño.z+.052f), marco, false);
        }

        void MuroConVentanas(float x,float inicio,float fin,int lado,params float[] centros)
        {
            const float ancho = 1.544f, y0 = 1.045f, y1 = 2.67f;
            float cursor = inicio;
            foreach(float z in centros)
            {
                float a = z-ancho*.5f, b = z+ancho*.5f;
                if(a<cursor || b>fin) throw new System.InvalidOperationException("El vano no cabe en el muro en Z=" + z);
                if(a-cursor>.003f) MuroX(x,cursor,a);
                Caja("Antepecho",arquitectura,new(x,y0/2,z),new(.181f,y0,ancho+.006f),pared);
                Caja("Zócalo bajo ventanal",arquitectura,new(x,.49f,z),new(.206f,.98f,ancho+.009f),azulejo,false);
                Caja("Dintel",arquitectura,new(x,(3.10f+y1)/2,z),new(.184f,3.10f-y1,ancho+.006f),pared);
                Ventana(x,z,lado,ancho,y0,y1);
                cursor = b;
            }
            if(fin-cursor>.003f) MuroX(x,cursor,fin);
        }

        void Ventana(float x,float z,int lado,float ancho,float y0,float y1)
        {
            Transform ventana = Grupo("Ventanal empotrado",arquitectura);
            ventana.position = new Vector3(x,y0,z);
            float alto=y1-y0;
            const float perfil=.057f;
            Caja("Alféizar de piedra",ventana,new(lado*.024f,-.028f,0),new(.333f,.075f,ancho+.137f),pared);
            Caja("Marco inferior",ventana,new(0,perfil*.5f,0),new(.164f,perfil,ancho),marco);
            Caja("Marco superior",ventana,new(0,alto-perfil*.5f,0),new(.16f,perfil,ancho),marco);
            Caja("Travesaño",ventana,new(lado*.013f,alto*.48f,0),new(.143f,.046f,ancho-.05f),marco);
            foreach(int signo in new[]{-1,1})
                Caja("Jamba",ventana,new(0,alto*.5f,signo*(ancho/2-perfil*.5f)),new(.16f,alto,perfil),marco);
            Caja("Montante",ventana,new(lado*.012f,alto*.5f,0),new(.144f,alto,.044f),marco);
            for(int columna=-1;columna<=1;columna+=2)
            for(int fila=0;fila<2;fila++)
            {
                float altoCristal=alto*.5f-(fila==0?.10f:.071f);
                var panel=Caja("Vidrio esmerilado",ventana,new(-lado*.008f,alto*(fila==0?.245f:.743f),columna*(ancho*.25f-.004f)),
                    new(.027f,altoCristal,ancho/2-.071f),vidrio);
                panel.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
            var luz = Grupo("Rebote frío del ventanal",ventana).gameObject.AddComponent<Light>();
            luz.transform.localPosition = new(lado*.28f,alto*.7f,.008f);
            luz.transform.rotation = Quaternion.LookRotation(new Vector3(lado,-.56f,.024f));
            luz.type=LightType.Spot; luz.color=new Color(.79f,.84f,.90f);
            luz.range=6.8f; luz.intensity=5.1f; luz.spotAngle=114f; luz.innerSpotAngle=55;
        }

        void Luz(Vector3 pos, float alcance, float intensidad, bool cálida = false, bool tubo = true)
        {
            if (tubo)
            {
                Caja("Carcasa del fluorescente",arquitectura,pos+Vector3.up*.188f,new(1.491f,.114f,.254f),marco,false);
                Caja("Tubo fluorescente",arquitectura,pos+Vector3.up*.119f,new(1.33f,.045f,.089f),foco,false);
                Caja("Balasto",arquitectura,pos+new Vector3(.61f,.238f,0),new(.167f,.03f,.125f),carbón,false);
                if(pos.y>3.2f)
                    for(int signo=-1;signo<=1;signo+=2)
                        Viga("Suspensión de luminaria",pos+new Vector3(signo*.57f,.225f,0),pos+new Vector3(signo*.57f,1.0f,0),.028f,carbón);
            }
            var light = Grupo(cálida ? "Luz cálida" : "Luz fría", arquitectura).gameObject.AddComponent<Light>();
            light.transform.position = pos;
            light.type = LightType.Point; light.range = alcance; light.intensity = intensidad;
            light.color = cálida ? new Color(1,.67f,.39f) : new Color(.80f,.86f,.96f);
            if (tubo)
            {
                light.type=LightType.Spot; light.transform.rotation=Quaternion.Euler(90,0,0);
                light.spotAngle=121;light.innerSpotAngle=64;
                light.intensity=intensidad*2.35f;
                light.shadows=LightShadows.Soft;
                light.shadowStrength=.87f;
            }
            if (tubo && pos.z < 15 && pos.z > 4) light.gameObject.AddComponent<LuzParpadeante>();
        }

        void Pupitre(float x, float z)
        {
            Caja("Cubierta de pupitre", arquitectura, new(x, .75f, z), new(1.15f, .104f, .63f), madera);
            for (int i = -1; i <= 1; i += 2)
            for (int j = -1; j <= 1; j += 2)
                Caja("Soporte", arquitectura, new(x + i * .48f, .35f, z + j * .25f), new(.057f,.7f,.057f), marco, false);
        }

        void Letrero(string nombre, Vector3 pos, float yaw)
        {
            var placa = Grupo(nombre, arquitectura);
            placa.position = pos; placa.rotation = Quaternion.Euler(0,yaw,0);
            var caja = Caja("Placa", placa, Vector3.zero, new(1.42f,.26f,.048f), marco, false);
            var texto = Grupo("Texto", caja.parent).gameObject.AddComponent<TextMeshPro>();
            texto.transform.localPosition = new Vector3(0,0,-.033f);
            texto.text = nombre; texto.fontSize = nombre.Length>11?1.62f:2.15f;
            texto.textWrappingMode=TextWrappingModes.NoWrap;
            texto.color = new Color(.77f,.79f,.78f);
            texto.alignment = TextAlignmentOptions.Center;
            texto.rectTransform.sizeDelta = new Vector2(1.39f,.23f);
        }

        ObjetoInteractuable Fragmento(string nombre, Vector3 pos, string prompt = "[E] Leer la nota")
        {
            var obj = Grupo(nombre, arquitectura);
            obj.localPosition = pos;
            var collider = obj.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(.47f,.16f,.36f);
            collider.isTrigger = true;
            Caja("Papel doblado", obj, Vector3.zero, new(.39f,.022f,.31f), papel, false);
            for (int i = -2; i <= 2; i++)
                Caja("Renglón manuscrito", obj, new(-.015f,.016f,i*.036f), new(.19f - .011f*i,.006f,.01f), carbón, false);
            var interacción = obj.gameObject.AddComponent<ObjetoInteractuable>();
            interacción.mensajeAlMirar = prompt;
            return interacción;
        }

        void NotaDePaso(string nombre, Vector3 pos, float giro, string texto)
        {
            var nota = Fragmento(nombre, pos, "[E] " + nombre);
            nota.transform.localRotation = Quaternion.Euler(-90,giro,0);
            nota.textoLectura = texto;
            nota.cambioCordura = 4;
        }

        static PrologoUmbral.Momento Momento(Vector3 pos, float radio, string frase, bool campana = false)
        {
            return new PrologoUmbral.Momento { posición = pos, radio = radio, frase = frase, campana = campana };
        }

        PresenciaPrologo Presencia(string nombre, Vector3 pos, bool grande, Vector3[] ruta)
        {
            var raíz = Grupo(nombre, utilería);
            raíz.position = pos;
            var silueta = Grupo("Silueta", raíz);
            var entidad = raíz.gameObject.AddComponent<PresenciaPrologo>();
            entidad.ruta = ruta; entidad.paso = grande ? 1.34f : 1.72f;
            entidad.alcance = grande ? 7.8f : 9f; entidad.cuerpo = silueta;
            var pisadas = raíz.gameObject.AddComponent<AudioSource>();
            pisadas.clip = Clip("Paso"); pisadas.playOnAwake = false; pisadas.spatialBlend = 1;
            pisadas.minDistance = 1; pisadas.maxDistance = 12; pisadas.pitch = grande ? .72f : 1.15f;
            pisadas.volume = grande ? .56f : .32f; entidad.pisadas = pisadas;
            entidad.grito=Clip(grande?"Garganta":"Aullido");
            ModelarPresencias.Crear(silueta,grande);
            return entidad;
        }

        Transform Punto(string nombre, Vector3 pos, float giro = 0)
        {
            var t = Grupo(nombre, utilería);
            t.SetPositionAndRotation(pos, Quaternion.Euler(0,giro,0));
            return t;
        }

        static Transform Grupo(string nombre, Transform padre = null)
        {
            var t = new GameObject(nombre).transform;
            t.SetParent(padre, false);
            return t;
        }

        Transform Caja(string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = nombre;
            go.transform.SetParent(padre, false); go.transform.localPosition = pos; go.transform.localScale = escala;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            if (mat.GetTexture("_BumpMap"))
            {
                var filtro = go.GetComponent<MeshFilter>();
                filtro.sharedMesh = superficies.Caja(filtro.sharedMesh,escala);
            }
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go.transform;
        }

        static AudioClip Clip(string nombre) => AssetDatabase.LoadAssetAtPath<AudioClip>(Recursos + "/Sonidos/" + nombre + ".wav");

        static Material Material(string nombre, string color, float brillo, string emisión = null, float fuerza = 1,
                                 string textura = null,float relieve = 1f)
        {
            string path = Recursos + "/Materiales/" + nombre + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            ColorUtility.TryParseHtmlString("#" + color, out Color baseColor);
            material.SetColor("_BaseColor", baseColor); material.SetFloat("_Smoothness", brillo);
            if (textura != null && TexturasUmbral.Conectar(material,textura,relieve))
            {
                material.SetTextureScale("_BaseMap",Vector2.one);
                material.SetTextureScale("_BumpMap",Vector2.one);
            }
            if (emisión != null)
            {
                ColorUtility.TryParseHtmlString("#" + emisión, out Color iluminación);
                material.EnableKeyword("_EMISSION"); material.SetColor("_EmissionColor", iluminación * fuerza);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            }
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
