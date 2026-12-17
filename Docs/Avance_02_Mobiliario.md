# CrisisLayerXR — bloque 2: mobiliario y estación provisional

Fecha: 27 de octubre de 2026.

## Abrir y revisar

Abre Assets/Scenes/Oficina_Avance.unity dentro del proyecto nuevo CrisisLayerXR. Todo el mobiliario existe fuera de Play y permanece guardado.

En Hierarchy, expande Oficina:

- **05_Mobiliario**: cuatro grupos Puesto_01 a Puesto_04 y dos macetas.
- Cada **Puesto** contiene tablero, cuatro patas, Monitor, Teclado, Raton y Silla. Mover el grupo completo conserva la relación entre sus piezas.
- Cada **Silla** agrupa asiento, respaldo, columna, base y apoyabrazos.
- **06_Estacion_Respuesta**: panel, rótulos, soporte, Extintor_Provisional y Alarma_Provisional.
- Los rótulos son Canvas en espacio mundial con texto nativo, guardados en la escena.

Para inspeccionar un objeto, selecciónalo en Hierarchy, coloca el cursor en Scene y pulsa F. Para moverlo, usa W o cambia Position en el Inspector. Guarda con Ctrl+S fuera de Play. Mantén libres el pasillo central y los accesos laterales.

Los materiales están en Assets/Materiales_Oficina: Madera_Clara, Metal_Gris, Pantalla_Azul, Extintor_Rojo y Planta_Verde, además de los colores anteriores. Cambiar Base Map modifica todos los objetos que compartan ese material. Duplica el material si quieres variar solo uno.

## Estado del avance

Guardado: cuatro escritorios con monitor, teclado y ratón, cuatro sillas, dos macetas y estación con extintor y alarma provisionales. Los monitores son formas decorativas, no pantallas funcionales. El extintor tiene collider, pero todavía no tiene Rigidbody ni XR Grab Interactable. La alarma todavía no ejecuta acciones.

No se añadieron paquetes ni lógica de juego. No hay generador durante Play. El auxiliar utilizado para escribir la escena mediante APIs del Editor se archivó fuera del proyecto después de usarlo.

## Comprobación realizada

- Unity 6000.4.12f1 guardó y reabrió Oficina_Avance.
- Se comprobó la presencia de cuatro puestos, cuatro sillas, dos macetas y la estación.
- Los materiales permanecen como assets tras reabrir.
- Una comprobación por rayos confirmó libres los huecos de las dos salidas y la línea central del pasillo a 1.1 m de altura. Esto no sustituye una prueba de navegación con jugador.
- Se renderizaron y revisaron vistas general e interior de la escena real.
- Se ajustaron los rótulos para respetar la profundidad y caber en el panel.
- Pendientes: desplazamiento en Play, simulador XR, selección, agarre, descarga, alarma funcional y personaje. No se declara probada ninguna de esas funciones.

Siguiente bloque recomendado: configurar el simulador XR y convertir únicamente el extintor en objeto agarrable, manteniendo la oficina editable.

La copia de seguridad previa de la escena y los registros están en work/furniture-block de este chat. SampleScene no se modificó.
