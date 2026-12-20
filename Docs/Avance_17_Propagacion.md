# Avance 17 · De la papelera a los documentos

Abre [Oficina_XR_Interior](../Assets/Scenes/Oficina_XR_Interior.unity) y pulsa **Empezar práctica**. La alarma y el gabinete mantienen su función. La práctica completa requiere controlar la papelera y la bandeja de documentos, en cualquier orden, antes de salir.

## Cómo mostrar la propagación

Mira a la izquierda de la impresora. Si quieres mostrar todas las fases, deja crecer el incendio mientras explicas la alarma y el extintor. El reloj de la simulación empieza al pulsar el botón de inicio.

| Tiempo aproximado sin intervenir | Qué se ve |
| --- | --- |
| 0 a 3 s | Humo en la papelera. |
| 3 a 10 s | La llama crece y aumenta el crepitar. |
| 14 s | Las chispas cruzan hacia la bandeja. |
| 15 a 18 s | Los documentos empiezan a humear. |
| 18 a 24 s | El fuego de los papeles crece y deja marcas. |

Un acierto temprano sobre la papelera adelanta la propagación. Es una secuencia programada para la demostración. Solo se propaga una vez y únicamente a esta bandeja. Los papeles sueltos de la oficina siguen siendo objetos físicos.

En el simulador, mantén **G** para sujetar el extintor y usa el **clic izquierdo** para descargar. El alcance del juego es de 3 m. Cada foco a máxima intensidad requiere unos 4,6 segundos de aciertos. El depósito comparte sus 18 segundos entre ambos. Si el chorro falla también gasta carga.

El panel indica el objetivo pendiente al controlar el primer foco. El humo de la sala se disipa después de controlar ambos. Cruza A o B para ver el resumen. Si sales antes, el resumen registra lo pendiente. **Repetir práctica** restaura la escena.

## Edición y pruebas

En **Hierarchy → Oficina → 07_Incidente_Practica** están la papelera, el segundo foco y las chispas. En **Foco - Documentos** puedes editar el mueble, la bandeja, las hojas, las marcas de quemado y los efectos. En **Localized Fire** puedes ajustar **Spread After Seconds**, **Smoke Only Seconds** y **Growth Seconds**. Si mueves solo la bandeja, revisa también el recorrido de las chispas.

Se quitaron los rótulos de materiales y los mensajes de diagnóstico al manipular la taza y el extintor. Los materiales siguen determinando la respuesta a los impactos. Las salidas, la alarma y las etiquetas del equipo conservan su señalización.

[Informe de Play Mode](Avance_17_PruebaPropagacion.json). El ensayo usa un interactor de prueba y sitúa la boquilla a dos metros de cada objetivo. Quedan pendientes el recorrido manual en el simulador, la percepción háptica en mandos físicos y la medición de rendimiento.

![Chispas](Propagacion/Focos_02.png)

![Ambos focos](Propagacion/Focos_03.png)

![Documentos pendientes](Propagacion/Focos_04.png)
