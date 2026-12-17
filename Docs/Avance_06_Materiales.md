# Avance 6 · Materiales y respuesta del extintor

Abre **Assets → Scenes → Oficina_XR_Materiales_Avance** en Unity. Las superficies de prueba están señaladas con **MADERA** en el primer escritorio del lado izquierdo y **METAL** en la bandeja cerca del punto de inicio, a la derecha.

1. Entra en Play y da foco a la pestaña Game. El extintor está detrás del punto inicial, en la estación de respuesta. Puedes mirar hacia allí manteniendo el botón derecho del ratón.
2. Pulsa **Y** para seleccionar el mando derecho y mantén **G** para tomar el extintor. Con el mando seleccionado, **R** alterna entre moverlo y girarlo con el ratón.
3. Toca la superficie señalada de madera. Se muestra el nombre y la intensidad por un instante. Se reproduce un golpe seco y aparece un destello cálido en el contacto.
4. Separa el extintor y repite más rápido sobre la misma mesa. El volumen y la intensidad visible deben subir. Prueba luego la bandeja de metal para comparar el timbre y el destello azulado.
5. Suelta **G** sobre el suelo para oír el impacto al caer. Vuelve a agarrarlo y mantén **G + clic izquierdo** para probar el sonido continuo de descarga y la supresión. Al soltar cualquiera de los dos controles debe detenerse el sonido de descarga.

El cuerpo del extintor representa acero pintado. El tipo de superficie que golpea se configura con **Impact Surface**. Los materiales físicos del collider controlan la fricción y el rebote. Los materiales URP controlan la apariencia. Puedes editar esas tres configuraciones por separado en el Inspector.

| Superficie | Fricción estática/dinámica | Rebote | Amplitud máxima de vibración | Duración del pulso |
|---|---:|---:|---:|---:|
| Madera | 0,58 / 0,48 | 0,035 | 0,46 | 85 ms |
| Bandeja de acero | 0,32 / 0,26 | 0,09 | 0,82 | 50 ms |
| Cuerpo de acero pintado | 0,40 / 0,32 | 0,04 | Depende de la superficie de contacto | Depende de la superficie de contacto |

La velocidad perpendicular a la superficie determina la intensidad del golpe. El umbral actual es 0,35 m/s y la intensidad llega al máximo a 3 m/s. Los contactos muy suaves quedan por debajo del umbral y el deslizamiento tangencial no cuenta como golpe fuerte. El simulador permite ver el destello y oír el sonido. Para sentir la vibración hay que probar con mandos compatibles.

Los cuatro archivos de audio son efectos sintéticos originales para el prototipo. Son ajustables por separado en **Assets → Respuesta_Extintor → Audio**. El muestrario de cuatro objetos, voz y texturas PBR completas quedan fuera de este bloque.
