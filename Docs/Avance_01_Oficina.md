# CrisisLayerXR — bloque 1: oficina básica

Proyecto: C:\Users\georg\Desktop\Desarrollo de videojuegos\CrisisLayerXR

Abre Assets/Scenes/Oficina_Avance.unity con doble clic. Todo está guardado y visible fuera de Play. SampleScene se conserva.

## Qué puedes editar

En Hierarchy, expande Oficina:

- 01_Suelo: suelo de aproximadamente 16 por 14 metros y pasillo central.
- 02_Paredes: cerramiento, ventanal provisional opaco y huecos laterales.
- 03_Salidas: salida A y salida B, cada una con plataforma exterior, barandas, marco y cartel.
- 04_Detalles: marcos del ventanal, zócalos y franjas turquesa.

Selecciona un objeto y pulsa F con el cursor en Scene. W activa la herramienta de mover, E la de rotar y R la de escalar, mientras no tengas pulsado el botón derecho del ratón. El Inspector permite escribir valores exactos en Transform. Ctrl+S guarda los cambios cuando estás fuera de Play.

Los materiales URP/Lit están en Assets/Materiales_Oficina. Selecciona uno y cambia Base Map para modificar su color. Si varios objetos comparten ese material, cambiará el color de todos ellos. Duplica el material si quieres un color distinto en un solo objeto.

Main Camera ofrece una vista elevada del avance en Game. Todavía no es un jugador y no permite caminar. Directional Light ilumina la escena. No se añadió techo para facilitar la edición.

## Alcance y estado

Hecho: oficina básica, colores similares al proyecto de referencia, dos salidas laterales de 2.5 m y objetos nativos editables. Sin generador durante Play ni scripts del juego original.

Comprobado con Unity 6000.4.12f1: guardado, reapertura, 41 componentes Renderer, referencias de materiales persistentes, dos huecos de salida despejados y colisión en ambas paredes laterales. Se renderizó y revisó una imagen real de la escena guardada. No se ejecutó una prueba de desplazamiento en Play.

Pendiente para siguientes bloques: mesas y sillas, estación del extintor, simulador XR, agarre y demás mecánicas. No se añadieron paquetes ni se cambió el renderizador. El ventanal es una representación opaca sencilla, no vidrio transparente.

El auxiliar de construcción se utilizó una sola vez desde el Editor para escribir la escena mediante las APIs de Unity y se archivó fuera del proyecto. No hay que pulsar un botón para que aparezca la oficina.
