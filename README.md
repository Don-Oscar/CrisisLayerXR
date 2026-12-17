# CrisisLayer XR

Práctica de respuesta ante un incidente en una oficina. Abrir el proyecto en Unity 6000.4.12f1 y seleccionar la primera escena de la lista de compilación. El prototipo utiliza XR Interaction Toolkit y XR Device Simulator.

El primer commit importa el trabajo local acumulado. Las escenas de avance y los informes en Docs son evidencia anterior a Git. Las numeraciones de los avances corresponden a versiones del prototipo, no al calendario de clases.

## Evidencias del laboratorio

| Semana | Evidencia disponible al iniciar Git | Alcance |
| --- | --- | --- |
| 9 | [Puerta y palanca](Docs/Avance_08_PruebaMecanismos.json) | Prueba de bisagra, resorte y desbloqueo con interactor de prueba. |
| 10 | [Materiales](Docs/Avance_07_PruebaMuestrario.json) | Señales hápticas registradas. Falta verificar la percepción con mandos físicos. |
| 11 | Voz | Pendiente en la importación inicial. |
| 12 | Rendimiento | Pendiente de medición tras el rediseño. |
| 13 | Fluidez y confort | Pendiente de evaluación con usuarios. |
| 14 | [Recorrido](Docs/Avance_12_PruebaRecorrido.json) | Menú, alarma, gabinete, extinción, salida y repetición en Play Mode. |
| 15 | [Preferencias de audio](Docs/Avance_12_PruebaOrientacion.json) | El volumen se conserva al repetir. Persistencia básica de preferencias. |

Para revisar la evidencia posterior, usar el historial de Git y los informes de cada cambio. La versión de escritorio simula las entradas de un visor y sus mandos.

## Avance 13 · Interior de la oficina

Abre [Oficina_XR_Interior](Assets/Scenes/Oficina_XR_Interior.unity) en Unity. El mobiliario y la iluminación se pueden editar sin entrar en Play. Para ver la planta desde arriba, oculta temporalmente el grupo «Oficina → 12_Interior → Falso techo» con el icono del ojo en Hierarchy. La escena anterior sigue disponible en [Orientación](Assets/Scenes/Oficina_XR_Orientacion_Avance.unity).

![Vista de la oficina en Unity](Docs/Interior/Oficina.png)

En el recorrido desde la estación, la papelera está a la izquierda de la fotocopiadora. El pasillo central queda libre. Se conservan el pulsador, el gabinete, la palanca y las dos salidas.

[Detalle de impresión](Docs/Interior/Impresion.png) · [Informe de Play Mode](Docs/Avance_13_PruebaInterior.json)

Las imágenes proceden de cámaras temporales de revisión, con la práctica en marcha. La prueba automatizada incluye una salida anticipada por A y otra por B después de controlar el foco. Se colocan el interactor, el extintor y el jugador para comprobar las acciones. Quedan pendientes el trayecto manual completo por la nueva oficina, el visor físico y las mediciones de rendimiento.

En esta versión la taza y los papeles son decorativos. El fuego se inicia activo y se reduce al aplicar la descarga. El crecimiento por fases queda para el siguiente avance.
