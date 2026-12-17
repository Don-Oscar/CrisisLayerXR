# CrisisLayerXR — avance 5: un foco que responde al extintor

Proyecto: `C:\Users\georg\Desktop\Desarrollo de videojuegos\CrisisLayerXR`.

## Abrir y probar

1. Abre ese proyecto en Unity 6000.4.12f1.
2. En Project entra a **Assets > Scenes** y abre **Oficina_XR_Fuego_Avance** con doble clic. Las escenas anteriores siguen disponibles.
3. Fuera de Play encontrarás la oficina y el grupo **Oficina > 07_Incidente_Practica**. Sus objetos están guardados y se pueden editar. Las llamas son un Particle System; verlas animadas requiere Play o la previsualización del componente en el Editor.
4. Pulsa Play y haz clic en **Game** para dirigir allí el teclado y el ratón.
5. El foco está en el pasillo central, delante de la posición inicial del jugador. El extintor sigue en la estación de respuesta, detrás de esa posición inicial: mira hacia ella manteniendo el botón derecho del ratón y moviéndolo.
6. Selecciona el mando derecho con **Y**, apunta al extintor y mantén **G** para agarrarlo. **T** selecciona el izquierdo. Con un mando seleccionado, **WASD** simula su joystick para desplazarte.
7. Acércate al foco sin tocarlo. La boquilla debe quedar a menos de **3 metros** del volumen de detección de las llamas. El eje azul local Z de **Origen_Descarga** es la dirección real de salida.
8. Mantén **G + clic izquierdo** para descargar. Apunta al centro de las llamas: el porcentaje del foco debe bajar, junto con la carga del extintor. Un impacto continuo tarda aproximadamente **4,5 segundos** en controlar el foco completo.
9. Aparta la boquilla, aléjate o coloca un obstáculo sólido entre ambos: la descarga sigue consumiendo carga, pero el foco no debe reducirse.
10. Suelta el clic o el agarre: deben detenerse las partículas y el consumo. Al llegar el foco a cero aparece **FOCO CONTROLADO**, se apagan las llamas y su luz. Suelta el gatillo para conservar la carga restante.
11. Detén Play y vuelve a iniciarlo para reiniciar el foco y recuperar los 18 segundos de carga. Este avance no incluye un botón de reinicio ni recarga durante la partida.

El simulador puede cambiar entre mover y rotar el mando con **R**. Mantén el foco en Game. Si no puedes apuntar o recoger el objeto, registra primero qué acción falla antes de modificar los scripts.

## Cómo está hecho

- **LocalizedFire.cs** controla un único foco abstracto. Su intensidad comienza en 1; la supresión la reduce hasta 0. El componente ajusta la emisión y tamaño de las partículas, la luz y el texto de estado. No se propaga ni se reenciende automáticamente.
- **ExtinguisherDischarge.cs** conserva el agarre, la activación y los 18 segundos de carga. Ahora, mientras descarga, lanza un rayo físico desde la boquilla. Solo el primer obstáculo válido dentro de alcance puede recibir el efecto. Ignora los colliders del propio extintor y los triggers ajenos al foco.
- El impacto resta **0,22 unidades de intensidad por segundo**. Es un valor de juego ajustable, no una medición física ni un modelo profesional de extinción.
- **Foco - Apuntar aqui** contiene un Sphere Collider marcado como Trigger: define la zona que puede recibir la descarga. Su base sólida es independiente.
- **Llamas**, **Luz_Foco** y **Estado_Foco** son objetos nativos guardados en la escena. El rótulo es un Canvas World Space colocado en el entorno. El indicador de carga anterior sigue siendo una interfaz de monitor, pendiente de adaptación para un visor físico.
- **Assets/Efectos_Foco/Llama_Naranja.mat** utiliza una textura suave existente y un gradiente de partículas amarillo/naranja que desaparece al terminar su vida.

Para ajustar el alcance o la velocidad de supresión, selecciona **Oficina > 06_Estacion_Respuesta > Extintor - Agarrable** y busca **Extinguisher Discharge** en Inspector. Cambia **Suppression Range** o **Suppression Per Second** fuera de Play. Si cambias el alcance, actualiza también la instrucción del rótulo del foco: el texto de ayuda de este avance indica 3 m.

## Alcance de la validación

El registro **Resultado_prueba_Foco.json** distingue el resultado real de la ejecución automática de lo pendiente. La prueba usa Play Mode, un XRDirectInteractor temporal, selección manual mediante XRI, sus eventos de activación y los raycasts de Unity. Reposiciona temporalmente el extintor y añade un obstáculo de prueba; esas modificaciones no se guardan. El primer intento no encontró un mando activo en el ejecutor batch, por lo que esta prueba de la mecánica no verifica las entradas del simulador.

Las imágenes de revisión se obtienen con una cámara temporal controlada. No acreditan una prueba humana con teclado y ratón ni una ejecución en Meta Quest.

Pendiente de comprobación humana: recoger desde su posición real, apuntar con el simulador, descargar con clic, legibilidad y sensación de uso. Hardware físico, comodidad y rendimiento en visor siguen pendientes.

## Qué queda para después

Una vez comprobado este ciclo manualmente, el siguiente bloque puede ser una alarma interactiva sencilla. Personajes, evacuación, puntuación, menús, audio y resultados quedan para etapas posteriores.
