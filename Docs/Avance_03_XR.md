# CrisisLayerXR — bloque 3: visor y mandos simulados

Proyecto: C:\Users\georg\Desktop\Desarrollo de videojuegos\CrisisLayerXR

## Ya está instalado

| Elemento | Estado |
|---|---|
| XR Interaction Toolkit 3.3.2 | Instalado desde Unity Registry. |
| Starter Assets | Muestra importada desde XRI 3.3.2. Aporta rig, controladores y acciones. |
| XR Device Simulator | Muestra importada desde XRI 3.3.2. Aporta visor y dos mandos virtuales. |
| OpenXR Plugin 1.16.1 | Instalado por referencias de las muestras. Ningún cargador de visor físico activado. |
| Input System 1.19.0 | Ya existía y se conservó. Active Input Handling ya estaba en Input System (New). |
| URP 17.4.0 | Ya existía y se conservó. |

No necesitas Google Toolkit, Meta XR SDK, Android Build Support ni un visor físico para esta prueba de simulación en el Editor. OpenXR instalado no acredita compatibilidad con Quest. No actives un cargador OpenXR ni la inyección automática global del simulador para repetir esta prueba: la escena ya contiene el simulador.

## Abrir y ver

1. Abre CrisisLayerXR con Unity 6000.4.12f1.
2. En Project abre **Assets > Scenes > Oficina_XR_Avance**, con doble clic.
3. En Hierarchy deben aparecer Oficina, XR Origin - Jugador, XR Device Simulator - Teclado y raton, XR Interaction Manager y la iluminación.
4. Pulsa Play y abre Game. No hay menú de misión ni botón Comenzar en este avance: el simulador funciona directamente.
5. Haz clic dentro de Game para darle el foco de teclado. Si los controles no responden, vuelve a hacer clic en Game antes de cambiar ajustes.

La cámara representa la vista del visor virtual. Los controladores representan los mandos. No aparecerá necesariamente un objeto de “gafas” delante de la cámara, porque estás mirando desde su posición. Para observar el rig desde fuera, cambia a Scene mientras Play sigue activo y expande XR Origin - Jugador.

## Controles del simulador instalado, XRI 3.3.2

| Entrada | Acción |
|---|---|
| T | Seleccionar el mando izquierdo. Pulsar de nuevo vuelve a modo cuerpo. |
| Y | Seleccionar el mando derecho. Pulsar de nuevo vuelve a modo cuerpo. |
| Tab | Alternar los dispositivos manipulados. |
| WASD con una mano seleccionada | Joystick virtual para locomoción del rig. |
| Ratón | Orientar el dispositivo seleccionado en modo rotación. |
| Mantener botón derecho y mover ratón | Orientar la cabeza virtual. |
| Mantener G | Agarrar el objeto al que apunta o se acerca el mando seleccionado. |
| Soltar G | Liberar el objeto. |
| R | Alternar el modo rotación/traslación del ratón del simulador. |
| V | Restablecer pose del dispositivo seleccionado. |
| Barra inversa (\) | Alternar bloqueo del cursor. |

No confundas R con reiniciar la escena ni con los controles de otras versiones de XRI. Para repetir desde el estado original, detén Play y vuelve a entrar. En esta escena no hay pausa de misión personalizada ni descarga del extintor.

Se desactivó la traslación libre del cuerpo con WASD para conservar la locomoción mediante CharacterController. Usa T o Y antes de WASD. Las teclas 1/2/3 cambian los destinos de ejes del simulador; déjalas en su valor inicial para esta práctica.

## Primera prueba manual

1. Comprueba que estás dentro de la oficina a una altura útil.
2. Pulsa T y prueba W para avanzar por el pasillo. Detente antes de una pared.
3. La estación está en la pared detrás del punto de inicio. Vuelve a modo cuerpo pulsando T y orienta la vista hacia ella con el ratón.
4. Acércate a la estación mediante T y WASD. Después selecciona el mando derecho con Y.
5. Orienta su rayo hacia el cuerpo del extintor y mantén G. Si no selecciona, ajusta el apuntado o acércate.
6. Mantén G mientras te desplazas un poco. Suelta G y observa que el objeto queda libre y responde a la gravedad.
7. Detén Play: el extintor debe regresar a la posición guardada en la escena.

Si el cursor queda bloqueado, usa la barra inversa. Mira el panel de ayuda oficial del simulador. Ante el primer error rojo en Console, copia el mensaje completo antes de cambiar paquetes.

## Qué puedes editar fuera de Play

La geometría sigue guardada como objetos normales. Oficina_Avance conserva la versión previa de edición. Oficina_XR_Avance es una copia independiente con los componentes XR. Los cambios de geometría en una de esas escenas no se sincronizan automáticamente con la otra. Modifica Oficina_XR_Avance si quieres conservar cambios para la prueba XR actual.

Selecciona Oficina > 06_Estacion_Respuesta > Extintor - Agarrable. En Inspector verás Capsule Collider, Rigidbody y XR Grab Interactable. El collider define el volumen físico, Rigidbody aporta gravedad, y XR Grab Interactable conecta el objeto con la selección del toolkit.

## Pruebas realmente ejecutadas

- Importación y compilación en Unity 6000.4.12f1.
- Guardado y reapertura de la escena XR con un rig, un simulador, un AudioListener y un extintor agarrable, sin scripts ausentes.
- Play Mode real con dispositivos de teclado y ratón sintéticos: altura inicial útil, extintor sobre soporte, selección de mandos con T/Y, desplazamiento W, agarre G, seguimiento durante desplazamiento y liberación.
- Para aislar el circuito de entrada/agarre, el extintor se reposicionó delante del mando solo durante la prueba automática y se desactivó temporalmente su gravedad. No se guardaron esos cambios.
- Los primeros intentos del test batch fallaron por ausencia de teclado y por enrutamiento de entrada al Editor sin foco de Game View. Se corrigió el ejecutor de prueba creando dispositivos y enviando temporalmente la entrada a Game View. No se editaron las muestras oficiales ni se aplicaron esos ajustes temporales al proyecto para el uso manual.

Pendientes: prueba humana de recorrido, apuntado al extintor en su estación, colisiones de locomoción contra paredes, uso en visor y comodidad. Descarga, alarma funcional y personaje todavía no forman parte de este avance nuevo.

El resultado detallado está en Docs/Avance_03_PruebaXR.json dentro del proyecto. El auxiliar de preparación y el ejecutor de pruebas se archivaron fuera de Assets después de usarlos. Permanecen los scripts oficiales de las muestras, que el simulador necesita.

## Si repites la instalación en otro proyecto

1. Window > Package Management > Package Manager.
2. Añadir paquete por nombre: com.unity.xr.interaction.toolkit, versión 3.3.2.
3. Añadir com.unity.xr.openxr, versión 1.16.1, para las referencias de estas muestras.
4. En XR Interaction Toolkit > Samples, importar Starter Assets y XR Device Simulator.
5. Colocar XR Origin (XR Rig), XR Device Simulator y un XR Interaction Manager en la escena. Mantener una sola cámara y un solo AudioListener.
6. Configurar Player > Active Input Handling como Input System Package (New). Reiniciar si Unity lo solicita.
7. Añadir Rigidbody y XR Grab Interactable al objeto con collider; configurar locomoción del rig. Instalar los paquetes por sí solo no crea estas conexiones.

En CrisisLayerXR estos pasos ya están preparados. No los repitas encima de la escena porque podrías duplicar cámaras o simuladores.

Referencias oficiales: documentación incluida en el paquete XRI 3.3.2 (XR Device Simulator y Starter Assets) y sus archivos .inputactions. [Descripción del simulador en la documentación de Unity](https://docs.unity.cn/Packages/com.unity.xr.interaction.toolkit@3.1/manual/xr-device-simulator-overview.html). Los controles de esta guía se contrastaron con los archivos de la versión instalada 3.3.2.
