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
| Cerrar la fusión | Esc |
| Reintentar tras un colapso | R o Enter |

Despiertas sentado frente a la pizarra de la sala 01. Cuando te levantes, pulsa **E** para abrir el cuaderno rojo sobre tu pupitre. La primera hoja despierta Curiosidad. Puedes dejar que el recuerdo termine o volver con **E** o **Espacio**. La puerta del salón queda a tu espalda. Cruza al pasillo y gira hacia la izquierda para llegar al patio techado.

Si pierdes la pista, pulsa **1** para buscar rastros. Lee los avisos de la escuela con **E**. Si te descubren, corta la línea de visión o usa una habilidad para ganar tiempo. Las presencias reaccionan al ruido de tus pasos.

Las cinco habilidades restantes se distribuyen en la biblioteca, la sala 02 y la Inspectoría. La nota de Dirección restaura la oficina y abre la mesa de fusiones. Reúne las seis habilidades y prueba una fusión para abrir el paso a la escalera. El prólogo termina al cruzar el último umbral. Cada reintento conserva el progreso de esa partida.

La distribución de eventos secundarios cambia entre partidas. Puedes fijar `Semilla Fija` en el objeto **Prólogo** para repetir la misma variante en el Editor.

## Rodaje

El tráiler usa las curvas del despertar y los gestos de las dos presencias del juego. Incluye cámaras e iluminación adicionales en los planos de persecución y un recuerdo ilustrado intercalado. Para repetir el render, inicia una partida nueva en el Editor. Desde la raíz del proyecto, ejecuta `unity command script run --file AgentScripts/RodajeUmbral.cs --entry RodajeUmbral.Trailer --timeout 270`. Detén Play después de la captura para recuperar el control normal. Se escriben 960 fotogramas en `Recordings/Umbral`. Para generar el MP4 desde esos fotogramas, ejecuta `AgentScripts/Montaje.ps1` con FFmpeg y Python con NumPy disponibles.
