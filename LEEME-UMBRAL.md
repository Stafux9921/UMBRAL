# Umbral · Prólogo

Abre esta carpeta desde Unity Hub con Unity 6000.6.11f1. Luego abre `Assets/Scenes/PrologoUmbral.unity` y pulsa **Play**. El prototipo anterior sigue disponible en `Assets/Scenes/SampleScene.unity`.

| Acción | Tecla |
| --- | --- |
| Omitir el despertar | Espacio |
| Mover y mirar | WASD y ratón |
| Interactuar | E |
| Agacharse | Ctrl izquierdo |
| Correr | Shift |
| Usar una habilidad despierta | 1–6 |
| Usar una fusión | 7–9 |
| Elegir dos habilidades en Dirección | 1–6 |
| Deshacer la última elección | Retroceso |
| Confirmar una fusión | Enter |
| Cerrar la mesa | Esc |
| Reintentar tras un colapso | R o Enter |

Despiertas sentado frente a la pizarra de la sala 01. Cuando te levantes, pulsa **E** para abrir el cuaderno rojo sobre tu pupitre. La primera hoja despierta Curiosidad. Puedes dejar que el recuerdo termine o volver con **E** o **Espacio**. La puerta del salón queda a tu espalda. Cruza al pasillo y gira hacia la izquierda para llegar al patio techado.

Si pierdes la pista, pulsa **1** para buscar rastros. Lee los avisos de la escuela con **E**. Si te descubren, corta la línea de visión o usa una habilidad para ganar tiempo. Las presencias reaccionan al ruido de tus pasos.

Las cinco habilidades restantes se distribuyen en la biblioteca, la sala 02 y la Inspectoría. La nota de Dirección restaura la oficina y abre la mesa de fusiones. Reúne las seis habilidades y prueba una fusión para abrir el paso a la escalera. El prólogo termina al cruzar el último umbral. Cada reintento conserva el progreso de esa partida.

La distribución de eventos secundarios cambia entre partidas. Puedes fijar `Semilla Fija` en el objeto **Prólogo** para repetir la misma variante en el Editor.

## Mesa de resonancia

En Dirección, lee el dorso de la fotografía y vuelve a pulsar **E** en el escritorio. Elige la primera hoja con una tecla del 1 al 6. La mesa destaca la hoja compatible y muestra el resultado, su coste de uso y su recarga. Pulsa el número de esa segunda hoja y confirma con **Enter**. Las dos habilidades originales se conservan. Para formar otra pareja vuelve a abrir la mesa.

| Hojas | Resultado | Uso |
| --- | --- | --- |
| 1 Curiosidad + 2 Resguardo | 7 Acecho Lúcido | Rastrea y reduce tu presencia durante 6 s |
| 5 Inquietud + 6 Rencor | 8 Embestida Sombría | Aturde durante 5 s y avanza hasta 4,3 m |
| 3 Calma + 4 Eco | 9 Resonancia Clara | Rastrea y recupera cordura durante 7 s lejos de las sombras |

## Grabación de la demostración

La captura usa el prólogo en Play, un teclado virtual, la cámara de primera persona y el HUD. Los cortes recolocan al jugador y a las sombras para mostrar cada caso. El daño, la recogida de las hojas, la IA y las fusiones los resuelve el juego. La banda sonora se monta después con los sonidos del proyecto. Cada sesión baraja cinco de las seis hojas.

Para repetir la grabación desde la raíz del proyecto, inicia Play en PrologoUmbral, espera al final del despertar sin tocar el cuaderno y ejecuta `unity command script run --file AgentScripts/PartidaUmbral.cs --entry PartidaUmbral.Grabar --timeout 650`. Detén Play al terminar. El montaje requiere PowerShell, Python con NumPy y FFmpeg con libass. Ejecuta `AgentScripts/EditarPartida.ps1` para escribir el vídeo con capítulos. El parámetro `-Salida` permite elegir otra ruta de MP4. La captura reemplaza las imágenes numeradas de `Recordings/Partida`.

## Movimiento de las sombras

Las dos sombras calculan cada apoyo en el mundo. Al caminar, girar y perseguir, la postura depende de la distancia real recorrida y de la rotación del cuerpo. La figura de Inspectoría tiene una zancada más corta y un paso más rápido. Un ruido desvía la mirada y luego el cuerpo. Tras un aturdimiento, la sombra comprueba si el jugador sigue a la vista antes de regresar a la patrulla. Las velocidades base se ajustan en el campo **Paso** de cada presencia.

Para volver a grabar la toma de movimiento, entra en Play, espera al final del despertar y ejecuta `unity command script run --file AgentScripts/PasosUmbral.cs --entry PasosUmbral.Despues --timeout 300`. Detén Play al terminar. La sesión usa posiciones de salida y luces de comparación temporales. Guarda 1200 imágenes a 60 fps y las posiciones de los tobillos en `Recordings/Actual`. El montaje con `AgentScripts/MontarPasos.ps1` usa además la toma previa de `Recordings/Anterior`. La banda de sonido sigue los apoyos de la versión actual.

## Rodaje

El tráiler usa las curvas del despertar y los gestos de las dos presencias del juego. Incluye cámaras e iluminación adicionales en los planos de persecución y un recuerdo ilustrado intercalado. Para repetir el render, inicia una partida nueva en el Editor. Desde la raíz del proyecto, ejecuta `unity command script run --file AgentScripts/RodajeUmbral.cs --entry RodajeUmbral.Trailer --timeout 270`. Detén Play después de la captura para recuperar el control normal. Se escriben 960 fotogramas en `Recordings/Umbral`. Para generar el MP4 desde esos fotogramas, ejecuta `AgentScripts/Montaje.ps1` con FFmpeg y Python con NumPy disponibles.
