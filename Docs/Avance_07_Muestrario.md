# Avance 7 · Muestrario de cuatro materiales

En Unity, abre **Assets → Scenes → Oficina_XR_Muestrario_Avance**. Los objetos están guardados en la escena y se pueden editar antes de entrar a Play.

1. Pulsa **Play** y haz clic en **Game**. Usa el botón derecho del ratón para mirar hacia la estación de respuesta, detrás del punto inicial.
2. Pulsa **Y** para seleccionar el mando derecho. Apunta al extintor y mantén **G** para agarrarlo. **R** alterna entre mover y girar el mando con el ratón. Con el mando seleccionado, **WASD** simula su joystick para caminar.
3. Toca con el extintor los objetos señalizados. Prueba la cara superior de cada uno. La mesa de madera y la caja naranja están a la izquierda, la bandeja metálica y la base de goma están a la derecha. La superficie de goma es la parte superior con bordes verdes.
4. Para comparar, da dos golpes de distinta velocidad sobre la misma superficie. Después, repite el mismo gesto en otra superficie. El rótulo indica el material y la intensidad, y aparece un destello en el contacto.
5. Para comprobar el foco, acércate, apunta y mantén **G + clic izquierdo**. El extintor conserva su carga limitada y el sonido continuo. Suelta el clic o el agarre para cortar la descarga.

| Objeto | Sonido | Destello | Amplitud háptica máxima | Duración |
|---|---|---|---:|---:|
| Tablero de madera | Golpe seco | Ámbar | 0,46 | 85 ms |
| Bandeja metálica | Golpe resonante | Azul | 0,82 | 50 ms |
| Caja de plástico | Chasquido hueco | Rosa | 0,35 | 65 ms |
| Base de goma | Golpe apagado | Verde | 0,25 | 120 ms |

Los dos sonidos nuevos son efectos sintéticos creados para el prototipo. Están en **Assets → Muestrario_Materiales → Audio**. En el Inspector de cada superficie, **Impact Surface** define su nombre, audio, color y pulso. El material físico del collider define fricción y rebote. La vibración usa la frecuencia predeterminada del dispositivo y su amplitud se escala con la intensidad del impacto.

La prueba automática está en **Docs → Avance_07_PruebaMuestrario.json**. Usa colisiones del motor a velocidad controlada y un canal de prueba para registrar los pulsos. Queda pendiente probar el recorrido con teclado y ratón y validar la percepción de la vibración con mandos físicos.
