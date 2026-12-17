# Avance 15 · Tazas de cerámica

La taza es una interacción opcional. La misión de incendio continúa durante la demostración. Romper una taza no consume el extintor ni impide completar el recorrido.

## Cómo mostrarla

1. Abre [la oficina](../Assets/Scenes/Oficina_XR_Interior.unity), entra en Play y pulsa **Empezar práctica**.
2. Busca una taza junto al ratón de un escritorio. En XR Device Simulator selecciona el mando derecho con **Y**, apunta a la taza y mantén **G** para sujetarla.
3. Levántala unos centímetros sobre la mesa, detén el movimiento y suelta **G**. Escucha el toque y observa en el panel el volumen y el pulso solicitado.
4. Vuelve a tomarla y muévela más allá del borde del escritorio. Suéltala desde la altura de la mesa para que choque contra el suelo.
5. Al terminar el recorrido, pulsa **Repetir práctica** para recuperar las cuatro tazas. También puedes reiniciar Play.

| Sobre el escritorio | Tras la caída |
| --- | --- |
| ![Cerámica](Taza/Taza_Entera.png) | ![Fragmentos](Taza/Taza_Rota.png) |

## Qué se puede explicar

La taza tiene un cuerpo rígido y un componente de agarre de XR Interaction Toolkit. Al chocar, el programa mide la velocidad relativa perpendicular a la superficie. Así distingue el golpe directo del movimiento lateral.

- Por debajo de 0,32 m/s se evitan sonidos por pequeños contactos.
- Desde 0,32 m/s, el volumen del sonido espacial y el pulso háptico aumentan con la velocidad.
- A partir de 3,1 m/s la taza queda fuera del agarre y se separa en 16 piezas físicas. Se reproduce un segundo sonido de cerámica rota.
- Al agarrar se solicita un pulso breve. Los impactos se comunican al mando que sostiene la taza o al que la soltó durante los siguientes 0,8 s. La pantalla indica la amplitud solicitada y el volumen de la fuente antes de aplicar la distancia y el volumen general.

Son ajustes del juego. Los dos sonidos se sintetizaron para el proyecto.

## Dónde editar

Expande **Oficina → 05_Mobiliario → Puesto_01 → Accesorios → Taza**. Los otros tres puestos tienen la misma estructura. En **Entera** puedes editar el cuerpo y los tres tramos del asa. **Fragmentos** se activa al romperse. En **Ceramic Mug** puedes ajustar el umbral de rotura y la duración de la respuesta después de soltar la taza.

[Informe de Play Mode](Avance_15_PruebaTaza.json) · [Código de la taza](../Assets/Scripts/CeramicMug.cs) · [Indicador](../Assets/Scripts/MugSignal.cs)

La prueba automatizada usa un interactor temporal y un receptor de pulsos de prueba. Quedan pendientes el manejo manual en el simulador, la percepción del sonido y la vibración con mandos físicos.
