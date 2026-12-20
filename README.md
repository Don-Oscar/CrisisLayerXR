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

## Estado del desarrollo · Avance 19.6

| Etapa | Estado | Evidencia |
| --- | --- | --- |
| 1 a 12 · Prototipo XR | Implementado y ensayado en Unity | [Recorrido](Docs/Avance_12_PruebaRecorrido.json) y [audio](Docs/Avance_12_PruebaOrientacion.json) |
| 13 · Rediseño de la oficina | Primera versión completada | [Interior](Docs/Avance_13_PruebaInterior.json) |
| 14 · Incendio y humo | Secuencia breve implementada y comprobada | [Prueba](Docs/Avance_14_PruebaIncendio.json) |
| 15 · Tazas de cerámica | Agarre, impactos, sonido espacial, pulsos y rotura implementados. Pendiente la prueba manual | [Guía y capturas](Docs/Avance_15_Taza.md) y [prueba](Docs/Avance_15_PruebaTaza.json) |
| 16 · Estación de respuesta y objetos móviles | Gabinete, extintor por piezas y física en la oficina | [Guía y capturas](Docs/Avance_16_Gabinete.md) y [prueba](Docs/Avance_16_PruebaGabinete.json) |
| 17 · Propagación | Papelera y documentos, dos focos independientes y limpieza de rótulos | [Guía y capturas](Docs/Avance_17_Propagacion.md) y [prueba](Docs/Avance_17_PruebaPropagacion.json) |
| 18 · Humo y derrota | Repisa, reserva de oxígeno, evacuación y reintento | [Guía y capturas](Docs/Avance_18_Humo.md) y [prueba](Docs/Avance_18_PruebaHumo.json) |
| 19.1 · Oficina | Acabados, luz cálida y tabique de impresión editables | [Guía y capturas](Docs/Avance_19_1_Oficina.md) y [prueba](Docs/Avance_19_1_PruebaOficina.json) |
| 19.2 · Mobiliario | Escritorios de roble y sillas por piezas en cuatro puestos | [Guía y capturas](Docs/Avance_19_2_Muebles.md) y [prueba](Docs/Avance_19_2_PruebaMuebles.json) |
| 19.3 · Equipos | Monitores, teclados, ratones, lámparas e impresora editables | [Guía y capturas](Docs/Avance_19_3_Equipos.md) y [prueba](Docs/Avance_19_3_PruebaEquipos.json) |
| 19.4 · Detalles | Plantas, documentos, papelera y útiles | [Guía y capturas](Docs/Avance_19_4_Detalles.md) y [prueba](Docs/Avance_19_4_PruebaDetalles.json) |
| 19.5 · Distribución | Puestos centrales, accesos al archivo y señalización por piezas | [Guía y capturas](Docs/Avance_19_5_Distribucion.md) y [prueba](Docs/Avance_19_5_PruebaDistribucion.json) |
| 19.6 · Incendio | Llamas editables, humo, brasas, hollín y enfriamiento | [Guía y capturas](Docs/Avance_19_6_Incendio.md) y [prueba](Docs/Avance_19_6_PruebaIncendio.json) |

Después del rediseño quedan la respuesta de voz, el historial de intentos, las pruebas de confort, la medición de rendimiento y el material final para la exposición. La sensación de vibración requiere validación con mandos físicos.

## Avance 18 · Incendio extendido

Si el fuego se extiende hasta la repisa se añade un tercer foco. Cuando la reserva llega al 0 %, el panel de derrota permite reintentar o volver al menú. [Ver guía de incendio y humo](Docs/Avance_18_Humo.md).

## Avance 17 · Dos focos de incendio

Consulta la [guía del avance 17](Docs/Avance_17_Propagacion.md). El material del avance 14 que sigue muestra la primera versión de la papelera.

## Avance 14 · Incendio breve en la papelera

La única escena de trabajo y compilación es [Oficina_XR_Interior](Assets/Scenes/Oficina_XR_Interior.unity). Las [11 escenas anteriores](Docs/Historial/Escenas/) conservan sus metadatos fuera de Assets. Para reproducir el estado anterior completo, consulta el commit 7b813a7. El historial incluye también la escena de ejemplo de la plantilla.

### Cómo mostrar el efecto

Pulsa Play y luego «Empezar práctica». Mira la papelera de la zona de impresión. El tiempo comienza con el botón de inicio. La práctica sigue abierta al alcanzar el máximo. Una descarga temprana que acierta detiene el crecimiento. El crepitar espacial y la luz acompañan a las llamas. El humo residual tarda hasta cuatro segundos en disiparse después de apagar el foco.

| Primeros 3 s | 5 s | 10 s | Tras extinguir |
| --- | --- | --- | --- |
| ![Humo](Docs/Incendio/01_Humo.png) | ![Llama](Docs/Incendio/02_Llama.png) | ![Máximo](Docs/Incendio/03_Pico.png) | ![Controlado](Docs/Incendio/04_Controlado.png) |

[Prueba automatizada de Play Mode](Docs/Avance_14_PruebaIncendio.json). Las capturas proceden de una cámara temporal de prueba. Falta verificar la experiencia manual con el simulador y con un visor físico.

### Cómo editar la oficina

En Hierarchy, expande Oficina y selecciona una pieza. Con el cursor sobre Scene pulsa F para encuadrarla. Edita fuera de Play y guarda la escena. Los grupos y sus hijos son objetos de la escena.

- **05_Mobiliario → Puesto_01 → Silla**. Mueve la silla entera o selecciona Asiento, Respaldo, los brazos o Base con ruedas. También hay puestos 02, 03 y 04.
- **05_Mobiliario → Puesto_01 → Accesorios**. Taza, Lámpara y Cajonera tienen sus propias piezas. La taza se puede agarrar y romper desde el avance 15. La lámpara se puede agarrar desde el avance 16. La cajonera se mantiene fija.
- **07_Incidente_Practica**. Mueve este grupo para trasladar juntos la papelera, la bandeja, los dos focos y sus efectos. Para cambiar tiempos, selecciona «Foco - Apuntar aqui» y ajusta Smoke Only Seconds y Growth Seconds en Localized Fire. El humo, las llamas y la luz aparecen como hijos.
- **12_Interior → Impresión**. Fotocopiadora, repisa, tabique y papeles del piso.

## Avance 13 · Interior de la oficina (registro anterior)

Abre [Oficina_XR_Interior](Assets/Scenes/Oficina_XR_Interior.unity) en Unity. El mobiliario y la iluminación se pueden editar sin entrar en Play. Para ver la planta desde arriba, oculta temporalmente el grupo «Oficina → 12_Interior → Falso techo» con el icono del ojo en Hierarchy. La escena anterior está archivada en [Orientación](Docs/Historial/Escenas/Oficina_XR_Orientacion_Avance.unity).

![Vista de la oficina en Unity](Docs/Interior/Oficina.png)

En el recorrido desde la estación, la papelera está a la izquierda de la fotocopiadora. El pasillo central queda libre. Se conservan el pulsador, el gabinete, la palanca y las dos salidas.

[Detalle de impresión](Docs/Interior/Impresion.png) · [Informe de Play Mode](Docs/Avance_13_PruebaInterior.json)

Las imágenes proceden de cámaras temporales de revisión, con la práctica en marcha. La prueba automatizada incluye una salida anticipada por A y otra por B después de controlar el foco. Se colocan el interactor, el extintor y el jugador para comprobar las acciones. Quedan pendientes el trayecto manual completo por la nueva oficina, el visor físico y las mediciones de rendimiento.

En el avance 13 la taza era decorativa y el fuego se iniciaba activo. Los avances 14 y 15 añadieron la progresión del incendio y la interacción con las tazas.
