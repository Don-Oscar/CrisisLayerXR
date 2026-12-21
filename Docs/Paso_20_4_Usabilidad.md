# CrisisLayer XR · Paso 20.4
## Controles del simulador y claridad de la práctica

Al empezar, pulsa **Y una vez** para seleccionar el mando derecho. Después usa **WASD**. Si cambias al modo de cámara con **U** y dejas de caminar, pulsa **Y** al ver la indicación. Si ya aparece «Derecho», el mando está seleccionado.

La ayuda bajo la carga del extintor cambia según el modo activo. El tamaño de letra subió de 12 a 14 y aumentó el contraste. **R** alterna entre mover y girar el mando. Mantén **G** para agarrar el extintor y añade el clic izquierdo para descargar. Si el chorro falla, comprueba la puntería, los obstáculos y la distancia. El alcance configurado es de 3 m.

En la primera comprobación de Windows, el panel ampliado del simulador cubría el letrero de la salida A. La demo inicia con la barra minimizada. Pulsa **+** para ver los controles y **−** para ocultarlos. El Editor puede recordar tu última elección.

### Qué se midió

Se compararon dos ejecuciones en una copia de la escena de Unity 6000.4.12f1, antes y después del ajuste. Se inyectaron entradas en el XR Device Simulator. En la prueba de agarre se usó el interactor de Unity por código y se orientó la boquilla de forma automática.

| Prueba | Resultado |
|---|---|
| W al inicio o tras U | La cámara avanzó 0 m en 0,5 s. Ahora aparece la instrucción de seleccionar el mando. |
| Y, luego W | Avance de 1,25 m en 0,5 s. Se repitió después de U y se recuperó el movimiento. |
| T, luego S | Desplazamiento de 1,25 m en 0,5 s con el mando izquierdo. |
| Giro | Una entrada horizontal de 50 unidades produjo 10° de giro. |
| Agarre | El extintor siguió un desplazamiento de 15 cm y dejó de descargar al soltarlo. |
| Descarga desde 4,8 m al centro del foco | Consumió 0,5 s de carga y la intensidad se mantuvo al 100 %. Apareció el aviso de puntería y distancia. |
| Descarga desde 2 m | La intensidad bajó del 100 al 89 % en medio segundo y apareció la confirmación de impacto. |
| Interfaz | Se comprobaron 68 lecturas de cuatro textos en 17 momentos. Cabían todos los caracteres, incluido el objetivo de dos líneas del gabinete. |
| Reinicio tras perder | Enter reinició la práctica con 100 % de oxígeno, 18 s de carga y alarma pendiente. |
| Regresión | Se superaron 151 comprobaciones automatizadas del recorrido existente, incluidos los desenlaces. |

### Duración sin intervenir sobre el incendio

El tiempo es el del juego, con paso de simulación controlado. Se tomaron muestras cada décima de segundo durante la espera larga. El recorrido incluye la prueba de movimiento inicial.

| Tiempo aproximado | Evento |
|---:|---|
| 3 s | Se enciende la papelera. |
| 18 s | Arden los documentos. |
| 46 s | El incendio llega a la repisa. |
| 77 s | El oxígeno llega al 45 %. |
| 96 s | Con el oxígeno al 20 % aparece «Evacúa por A o B». |
| 110 s | Se agota el oxígeno y aparece la derrota. |

Quedaron **unos 14 s desde la alerta crítica**. La densidad de niebla registrada fue 0,1777. Desde la cámara de prueba se distinguía el letrero de la salida B. Conviene comprobar si una persona nueva identifica una ruta a tiempo antes de ajustar la dificultad. La barra de oxígeno representa una mecánica del juego.

### Edición en Unity

- Abre `Assets/Scenes/Oficina_XR_Interior.unity`. Selecciona `Pantallas_de_Practica` y busca **Practice Presentation → Ayuda del simulador**. Puedes cambiar cada mensaje. Conserva `{0}` en el de descarga para mostrar el alcance del extintor.
- Busca `Ayuda` en la jerarquía para editar fuente, tamaño y color. El texto de inicio se edita en `Inicio → Tarjeta → Teclas`.
- Se conservaron los 3.726 GameObjects serializados, sus identificadores y todas las transformaciones. Se editaron tres componentes de la escena y el script de presentación. Tras la prueba de regresión se ajustó únicamente el valor inicial del panel del simulador en su prefab de interfaz compartido. El arranque, la apertura y el cierre se comprobaron en Windows a 1920 × 1080 con Direct3D 11 mediante eventos de los botones. Se mantuvieron los ajustes de calidad, iluminación, humo, materiales, físicas, velocidad y tiempos.

### Para explicar el avance

«Reprodujimos un problema con las teclas de movimiento. Al cambiar de modo, el simulador dejaba de enviar el desplazamiento al jugador. Añadimos una indicación para recuperar el mando y una confirmación del impacto del extintor. Conservamos las piezas editables y comprobamos los recorridos con pruebas automáticas. La siguiente prueba es observar si alguien puede completar la práctica sin ayuda.»

Quedan pendientes la evaluación con personas, el confort y la respuesta háptica en un visor físico. Los datos de rendimiento de la presentación corresponden al paso 20.3. En este paso se evaluó la interacción.
