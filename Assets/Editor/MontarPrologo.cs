using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class MontarPrologo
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
        correccion.saturation.Override(-12); correccion.postExposure.Override(.18f);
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

    sealed class MontarPrologoEscena
    {
        Material pared, piso, marco, vidrio, madera, carbón, sombra, abrigo, foco, azulejo, papel, tibio, ojos;
        Mesh faceta;
        Transform arquitectura, utilería;

        public void Crear()
        {
            Directory.CreateDirectory(Recursos + "/Materiales");
            AssetDatabase.Refresh();
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            pared = Material("Enlucido ceniza", "777C81", .11f, pátina: "Enlucido");
            azulejo = Material("Zócalo escuela", "515962", .28f, pátina: "Zocalo");
            piso = Material("Baldosa húmeda", "696B6C", .41f, pátina: "Baldosa");
            marco = Material("Acero gastado", "424A53", .25f, pátina: "Acero");
            vidrio = Material("Vidrio opaco", "526979", .45f, "1B2F42", 1.2f);
            madera = Material("Madera escolar", "5D554B", .24f);
            carbón = Material("Carbón", "131822", .12f);
            sombra = Material("Piel de sombra", "202935", .13f);
            abrigo = Material("Abrigo de Inspectoría", "47515D", .12f);
            foco = Material("Fluorescente", "758CA0", .28f, "BCCFED", 2.4f);
            tibio = Material("Recuerdo cálido", "958068", .25f);
            papel = Material("Papel recordado", "D89952", .33f, "EBA158", 1.65f);
            ojos = Material("Mirada", "8B969D", .4f, "83949F", 1.35f);
            faceta = CrearFaceta();
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.17f, .19f, .23f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.065f, .087f, .113f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = .035f;

            arquitectura = Grupo("01  Pasillo Oeste y sala inicial");
            Piso(0, 7.5f, 4.8f, 17);
            Piso(-6.2f, 9, 7.6f, 8);
            MuroX(-2.4f, -1, 7.75f); MuroX(-2.4f, 10.25f, 16);
            MuroX(2.4f, -1, 16); MuroZ(-1, -2.4f, 2.4f);
            MuroX(-10, 5, 13); MuroZ(5, -10, -2.4f); MuroZ(13, -10, -2.4f);
            Luz(new(0, 2.85f, 2), 6, 0.75f); Luz(new(0, 2.85f, 8), 7, 1.25f); Luz(new(0, 2.85f, 14), 8, .95f);
            for (int z = 2; z <= 12; z += 2)
            {
                Caja("Casillero", arquitectura, new(2.09f, 1.07f, z), new(.51f, 2.12f, .82f), marco);
                Caja("Ranura", arquitectura, new(1.827f, 1.57f, z), new(.02f, .04f, .47f), vidrio, false);
                Caja("Manilla", arquitectura, new(1.80f, 1.02f, z+.14f), new(.063f, .09f, .035f), carbón, false);
            }
            for (int z = 3; z <= 14; z += 3) VentanaX(-2.28f, z, 1);
            Caja("Gota de luz desde la sala", arquitectura, new(-2.17f, .085f, 9.35f), new(.04f,.065f,.78f), vidrio, false);
            Luz(new(-2.74f,.64f,9.1f), 4.25f, 1.6f, true, false);
            NotaDePaso("Circular de portería", new(1.817f, 1.28f, 4.07f), 90,
                "PORTERÍA · ÚLTIMO TURNO\n\nAl oír el timbre, dejar la sala 01 entreabierta. Hay alguien que siempre vuelve a buscar su cuaderno.");
            Letrero("SALA  01", new(-2.3f, 2.57f, 9), 270);
            Caja("Pizarra", arquitectura, new(-9.79f, 1.56f, 9.3f), new(.13f, 1.25f, 4.0f), carbón);
            Luz(new(-6.3f, 2.44f, 9), 7.6f, 2.5f, true, false);
            Pupitre(-5.7f, 9); Pupitre(-7.15f, 6.4f); Pupitre(-5.1f, 11.3f); Pupitre(-8.1f, 11.1f);
            var entrada = Fragmento("Nota en el cuaderno tibio", new(-5.7f, .83f, 9));
            var bloqueoHall = Caja("Reja del hall", arquitectura, new(0, 1.49f, 15.8f), new(4.75f, 2.98f, .18f), marco).gameObject;

            arquitectura = Grupo("02  Hall central y salas");
            Piso(0, 24, 22, 16); Piso(-14, 24.5f, 6, 11); Piso(14, 24.5f, 6, 11);
            MuroZ(16, -11, -2.4f); MuroZ(16, 2.4f, 11);
            MuroZ(32, -11, -2); MuroZ(32, 2, 11);
            foreach (int lado in new[] { -1, 1 })
            {
                MuroX(lado * 11, 16, 22.5f); MuroX(lado * 11, 25.5f, 32);
                MuroX(lado * 17, 19, 30);
                MuroZ(19, Mathf.Min(lado * 11, lado * 17), Mathf.Max(lado * 11, lado * 17));
                MuroZ(30, Mathf.Min(lado * 11, lado * 17), Mathf.Max(lado * 11, lado * 17));
                Luz(new(lado * 14, 2.7f, 24), 9, 1.35f, lado == -1, false);
                foreach (float z in new[] { 19.5f, 28.5f })
                    Caja("Pilar de hormigón", arquitectura, new(lado * 4.4f, 1.56f, z), new(.8f, 3.12f, .78f), pared);
                Caja("Banca", arquitectura, new(lado * 6.6f, .31f, 24), new(.57f, .62f, 3.4f), madera);
                Pupitre(lado * 14, 21.2f); Pupitre(lado * 15, 27.7f);
            }
            for (int z = 18; z < 32; z += 3)
            {
                Caja("Viga del patio techado", arquitectura, new(0,2.94f,z), new(21.8f,.20f,.21f), marco, false);
                Caja("Ventanal empañado alto", arquitectura, new(-10.86f,2.40f,z), new(.07f,.76f,1.42f), vidrio, false);
                Caja("Ventanal empañado alto", arquitectura, new(10.86f,2.40f,z), new(.07f,.76f,1.42f), vidrio, false);
            }
            Letrero("PATIO TECHADO", new(0, 2.59f, 16.42f), 0);
            Letrero("BIBLIOTECA", new(-10.92f, 2.55f, 24), 270);
            Letrero("SALA  02", new(10.92f, 2.55f, 24), 90);
            Luz(new(0, 2.91f, 22), 11, 2.1f); Luz(new(0, 2.91f, 28), 11, 1.8f);
            var bibliotecaA = Fragmento("Fragmento de biblioteca A", new(-14, .88f, 21.2f));
            var bibliotecaB = Fragmento("Fragmento de biblioteca B", new(-15, .88f, 27.7f));
            var salaA = Fragmento("Fragmento de sala A", new(14, .88f, 21.2f));
            var salaB = Fragmento("Fragmento de sala B", new(15, .88f, 27.7f));
            NotaDePaso("Aviso del patio", new(-8f,1.55f,31.89f), 180,
                "AVISO A LOS CURSOS\n\nDurante el recreo, eviten el patio techado si el inspector está haciendo la ronda. Si lo oyen detenerse, esperen a que vuelva a caminar.");
            var sucesoA = Caja("Hoja suspendida", arquitectura, new(-14, 1.8f, 25.8f), new(.37f, .02f, .54f), tibio, false);
            sucesoA.localRotation = Quaternion.Euler(22, 24, -28);
            var sucesoB = Caja("Silla suspendida", arquitectura, new(16.15f, 1.6f, 25.2f), new(.44f, .71f, .51f), madera, false);
            sucesoB.localRotation = Quaternion.Euler(34, 22, 30);

            arquitectura = Grupo("03  Inspectoría y Dirección");
            Piso(0, 39, 4, 14); Piso(-5.5f, 37, 7, 6); Piso(6, 42, 8, 8);
            MuroX(-2, 32, 35.25f); MuroX(-2, 37.75f, 46);
            MuroX(2, 32, 40.75f); MuroX(2, 43.25f, 46);
            MuroX(-9, 34, 40); MuroZ(34, -9, -2); MuroZ(40, -9, -2);
            MuroX(10, 38, 46); MuroZ(38, 2, 10); MuroZ(46, 2, 10);
            Letrero("INSPECTORÍA", new(-1.89f, 2.53f, 36.5f), 270);
            Letrero("DIRECCIÓN", new(1.89f, 2.53f, 42), 90);
            Luz(new(0, 2.81f, 36), 7, 1.37f); Luz(new(0, 2.81f, 42), 7, .8f);
            VentanaX(1.87f, 34.25f, -1); VentanaX(1.87f, 38.2f, -1); VentanaX(-1.87f, 43.7f, 1);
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
            var bloqueoSalida = Caja("Reja hacia la escalera", arquitectura, new(0, 1.48f, 46.15f), new(3.95f, 2.94f, .13f), marco).gameObject;
            for (int i = 0; i < 7; i++) Caja("Peldaño", arquitectura, new(0, .08f * (i + 1), 54 + i * .52f), new(3.1f, .16f * (i + 1), .52f), piso);
            Letrero("ESCALERA", new(0, 2.63f, 58.7f), 0);
            NotaDePaso("Nota arrugada junto a la escalera", new(-1.88f,1.55f,49.4f), -90,
                "SI TODAVÍA ESTÁS AQUÍ\n\nSube despacio. Se alcanza a oír el patio desde el primer descanso.");
            var salida = Fragmento("El umbral", new(0, 2.12f, 58.55f), "[E] Escuchar al otro lado");
            salida.repetible = true;
            salida.transform.localScale = new Vector3(1.3f, 1.8f, .08f);

            utilería = Grupo("Presencias y puntos seguros");
            var hall = Presencia("Vigilante del hall", new(-2.75f, 0, 24), true, new[] { new Vector3(-4, 0, 22), new Vector3(4, 0, 22), new Vector3(4, 0, 27), new Vector3(-4, 0, 27) });
            var oficinas = Presencia("Figura de Inspectoría", new(.95f, 0, 38), false, new[] { new Vector3(.95f, 0, 34), new Vector3(.95f, 0, 39.5f), new Vector3(.95f, 0, 44.5f), new Vector3(-.8f, 0, 41) });
            var pl = Grupo("Jugador");
            pl.position = new Vector3(0, .05f, 1.15f);
            var ctl = pl.gameObject.AddComponent<CharacterController>();
            ctl.radius = .29f; ctl.height = 1.75f; ctl.center = new Vector3(0, .88f, 0); ctl.stepOffset = .27f;
            var cámara = Grupo("Main Camera", pl);
            cámara.localPosition = new Vector3(0, 1.61f, 0);
            cámara.tag = "MainCamera";
            var vista = cámara.gameObject.AddComponent<Camera>();
            vista.clearFlags = CameraClearFlags.SolidColor; vista.backgroundColor = RenderSettings.fogColor;
            vista.nearClipPlane = .045f; vista.fieldOfView = 70;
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
                Momento(new(0,0,1.4f), 2.4f, "Sentiste pasar días, luego semanas, meses y finalmente años."),
                Momento(new(0,0,7.0f), 3.1f, "El timbre suena como si viniera de muy lejos. Quedó una sala entreabierta.", true),
                Momento(new(-5.8f,0,9), 3.2f, "Ese pupitre está tibio. Todo lo demás se siente muerto."),
                Momento(new(0,0,18.1f), 3.8f, "Hay algo en el patio techado. Escucha cómo arrastra los pies."),
                Momento(new(0,0,34.4f), 3.5f, "Inspectoría. Al otro lado del vidrio, alguien dejó de moverse."),
                Momento(new(5,0,42.1f), 3.2f, "Reconoces la oficina, aunque no recuerdas haber entrado nunca."),
                Momento(new(0,0,51.9f), 3.3f, "Los pasos se quedaron atrás. Ahora parece que alguien te llama.")
            };
            director.puntosSeguros = new[] { Punto("Inicio", pl.position), Punto("Entrada al hall", new(0,.05f,17.5f)),
                Punto("Sector administrativo", new(0,.05f,32.7f)), Punto("Refugio Dirección", new(5.1f,.05f,42.1f), -90) };
            director.ilustraciones = Enumerable.Range(0, 7).Select(i => AssetDatabase.LoadAssetAtPath<Texture2D>(Recursos + "/Recuerdos/Recuerdo" + i + ".png")).ToArray();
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

        void Piso(float x, float z, float ancho, float fondo)
        {
            Caja("Piso", arquitectura, new(x, -.12f, z), new(ancho, .24f, fondo), piso);
            Caja("Cielo raso", arquitectura, new(x, 3.24f, z), new(ancho, .24f, fondo), marco);
            for (float linea = z - fondo / 2 + 1; linea < z + fondo / 2; linea++)
                Caja("Junta transversal", arquitectura, new(x, .002f, linea), new(ancho, .004f, .012f), marco, false);
            for (float linea = x - ancho / 2 + .8f; linea < x + ancho / 2; linea += .8f)
                Caja("Junta longitudinal", arquitectura, new(linea, .001f, z), new(.012f, .004f, fondo), marco, false);
        }

        void MuroX(float x, float a, float b) => Muro(new(x, 1.55f, (a+b)/2), new(.18f, 3.1f, b-a));
        void MuroZ(float z, float a, float b) => Muro(new((a+b)/2, 1.55f, z), new(b-a, 3.1f, .18f));

        void Muro(Vector3 centro, Vector3 tamaño)
        {
            Caja("Muro", arquitectura, centro, tamaño, pared);
            Caja("Zócalo", arquitectura, new(centro.x,.49f,centro.z), new(tamaño.x+.025f,.98f,tamaño.z+.025f), azulejo, false);
            Caja("Perfil superior", arquitectura, new(centro.x,.99f,centro.z), new(tamaño.x+.052f,.044f,tamaño.z+.052f), marco, false);
        }

        void VentanaX(float x, float z, int lado)
        {
            Caja("Marco del ventanal", arquitectura, new(x,1.95f,z), new(.072f,1.17f,1.85f), carbón,false);
            for (int j = -1; j <= 1; j++)
                Caja("Vidrio frío", arquitectura, new(x + lado*.042f,1.95f,z+j*.56f), new(.012f,1.04f,.51f), vidrio,false);
        }

        void Luz(Vector3 pos, float alcance, float intensidad, bool cálida = false, bool tubo = true)
        {
            if (tubo) Caja("Tubo fluorescente", arquitectura, pos + Vector3.up * .13f, new(1.35f,.07f,.14f), foco, false);
            var light = Grupo(cálida ? "Luz cálida" : "Luz fría", arquitectura).gameObject.AddComponent<Light>();
            light.transform.position = pos;
            light.type = LightType.Point; light.range = alcance; light.intensity = intensidad;
            light.color = cálida ? new Color(1,.67f,.39f) : new Color(.65f,.78f,1);
            if (tubo) light.shadows = LightShadows.Soft;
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
            texto.text = nombre; texto.fontSize = 2.75f; texto.color = new Color(.81f,.85f,.87f);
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
            nota.transform.localRotation = Quaternion.Euler(90,giro,0);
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
            float ancho = grande ? .67f : .36f;
            for (int lado = -1; lado <= 1; lado += 2)
            {
                Faceta("Pierna", silueta, new(lado * ancho * .42f,.61f,0), new(ancho*.53f,1.25f,.32f), carbón, 5 * lado);
                Faceta("Brazo", silueta, new(lado * ancho * .99f, grande ? 1.32f : 1.41f,.09f), new(ancho*.58f,1.25f,.31f), grande ? sombra : abrigo, lado * (grande ? -12 : -5));
                Faceta("Mano", silueta, new(lado * ancho * 1.12f,.69f,.12f), new(.14f,.27f,.19f), carbón, lado * -13);
            }
            Faceta("Torso", silueta, new(0,1.62f,0), new(ancho * 1.74f,grande ? 1.24f : 1.57f,grande ? .63f : .38f), grande ? sombra : abrigo, 0);
            if (grande) Faceta("Hombros pesados", silueta, new(0,2.22f,-.055f), new(1.72f,.65f,.64f), carbón, 0);
            float cabeza = grande ? 2.51f : 2.45f;
            Faceta("Rostro velado", silueta, new(0,cabeza,.22f), new(grande ? .49f : .34f,.59f,.45f), carbón, grande ? 10 : -20);
            if (grande)
            {
                Caja("Ojo", silueta, new(-.085f,cabeza+.023f,.401f), new(.035f,.032f,.012f), ojos, false);
                Caja("Ojo", silueta, new(.085f,cabeza+.023f,.401f), new(.035f,.032f,.012f), ojos, false);
            }
            else Caja("Mirada", silueta, new(0,cabeza+.025f,.426f), new(.21f,.027f,.016f), ojos, false).localRotation = Quaternion.Euler(0,0,-16);
            return entidad;
        }

        void Faceta(string nombre, Transform padre, Vector3 pos, Vector3 tamaño, Material mat, float giro)
        {
            var pieza = Caja(nombre, padre, pos, tamaño, mat, false);
            pieza.GetComponent<MeshFilter>().sharedMesh = faceta;
            pieza.localRotation = Quaternion.Euler(0, 23, giro);
        }

        static Mesh CrearFaceta()
        {
            string recurso = Recursos + "/Silueta facetada.asset";
            var guardada = AssetDatabase.LoadAssetAtPath<Mesh>(recurso);
            if (guardada) return guardada;
            var contorno = new[] { new Vector2(-.33f,.5f), new Vector2(.33f,.5f), new Vector2(.5f,.33f),
                new Vector2(.5f,-.33f), new Vector2(.33f,-.5f), new Vector2(-.33f,-.5f), new Vector2(-.5f,-.33f), new Vector2(-.5f,.33f) };
            var vertices = new System.Collections.Generic.List<Vector3>();
            var caras = new System.Collections.Generic.List<int>();
            void Tri(Vector3 a, Vector3 b, Vector3 c)
            {
                int inicio = vertices.Count;
                vertices.Add(a); vertices.Add(b); vertices.Add(c);
                caras.Add(inicio); caras.Add(inicio + 1); caras.Add(inicio + 2);
            }
            Vector3 V(int i, float y, float ancho) => new Vector3(contorno[i].x * ancho, y, contorno[i].y * ancho);
            for (int i = 0; i < 8; i++)
            {
                int j = (i+1)%8;
                Tri(V(i,-.5f,.71f), V(j,-.5f,.71f), V(j,.33f,1));
                Tri(V(i,-.5f,.71f), V(j,.33f,1), V(i,.33f,1));
                Tri(V(i,.33f,1), V(j,.33f,1), V(j,.5f,.72f));
                Tri(V(i,.33f,1), V(j,.5f,.72f), V(i,.5f,.72f));
                Tri(Vector3.up * .5f, V(i,.5f,.72f), V(j,.5f,.72f));
                Tri(Vector3.down * .5f, V(j,-.5f,.71f), V(i,-.5f,.71f));
            }
            var malla = new Mesh { name = "Silueta facetada" };
            malla.SetVertices(vertices); malla.SetTriangles(caras,0); malla.RecalculateNormals();
            AssetDatabase.CreateAsset(malla, recurso);
            return malla;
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

        static Transform Caja(string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = nombre;
            go.transform.SetParent(padre, false); go.transform.localPosition = pos; go.transform.localScale = escala;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go.transform;
        }

        static AudioClip Clip(string nombre) => AssetDatabase.LoadAssetAtPath<AudioClip>(Recursos + "/Sonidos/" + nombre + ".wav");

        static Material Material(string nombre, string color, float brillo, string emisión = null, float fuerza = 1, string pátina = null)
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
            if (pátina != null)
            {
                material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Recursos + "/Superficies/" + pátina + ".png"));
                material.SetTextureScale("_BaseMap", new Vector2(2, 1));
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
