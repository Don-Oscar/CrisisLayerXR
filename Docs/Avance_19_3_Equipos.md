# Paso 19.3 · Equipos de la oficina

Abre `Assets/Scenes/Oficina_XR_Interior.unity` y, con Play detenido, despliega **Oficina → 05_Mobiliario → Puesto_04**. Selecciona un objeto, coloca el puntero sobre la vista **Scene** y pulsa **F** para encuadrarlo. Activa el icono del sol para ver la luz de escena.

![Equipos en el puesto 04](Equipos_19_3/Conjunto.png)

## Edición en Hierarchy

Los cuatro puestos contienen los mismos grupos de equipos. Las piezas están guardadas en la escena y se pueden seleccionar, mover u ocultar desde el Inspector.

| Ruta a partir de cada puesto | Qué puedes ajustar |
| --- | --- |
| Monitor interactivo → Monitor | Peana, pie, bisagra y cable. En **Panel basculante** se encuentran la pantalla, la carcasa, la nota adhesiva, la rejilla y el piloto. |
| Teclado por piezas | Las 105 teclas se organizan en **Principal**, **Función**, **Navegación** y **Numérico**. Cada tecla es un objeto independiente. |
| Raton | Carcasa inferior en la raíz, cubierta curva, clic izquierdo y derecho, rueda, junta y sensor. |
| Accesorios → Lámpara | Pie, interruptor, brazos, pivotes, muelles, cable y tulipa. Al rotar la tulipa también se orienta su luz cálida. |

Para modificar la impresora, abre **Oficina → 12_Interior → Impresión → Multifunción**. Encontrarás el chasis, los cuatro casetes, el alimentador automático, los rodillos, la salida de copias y el panel de control.

![Impresora en Unity](Equipos_19_3/Copias.png)

## Interacción y materiales

El monitor, el teclado, el ratón y la lámpara se agarran como equipos completos. La impresora está fija y el paquete **Copias** se puede levantar. Las teclas, botones y bandejas son piezas visuales sin acciones individuales en Play. Las pantallas muestran imágenes estáticas con datos ficticios.

Los recursos se encuentran en `Assets/Equipos_19_3`. La carpeta **Geometría** agrupa las mallas por tipo de equipo. **Materiales** y **Texturas** contienen los acabados, las leyendas y las imágenes de pantalla. Si quieres cambiar un único monitor, duplica su material, cambia la textura y asigna el duplicado a **Pantalla**.

Para mover un equipo entero conserva su objeto raíz con el Rigidbody y el XR Grab Interactable. Los colliders aproximan el volumen de cada equipo. Si cambias mucho la geometría, revisa también su tamaño y posición.

## Validación

[Informe automatizado de Play Mode](Avance_19_3_PruebaEquipos.json) · [Monitor](Equipos_19_3/Pantalla.png) · [Teclado](Equipos_19_3/Teclado.png) · [Ratón](Equipos_19_3/Raton.png) · [Flexo](Equipos_19_3/Lampara.png) · [Panel de copia](Equipos_19_3/Panel.png)

Unity ejecutó 114 comprobaciones automatizadas sobre una copia de la escena. Se verificaron las mallas, los materiales, las luces y la cantidad de teclas en los cuatro puestos. El interactor XR de prueba levantó el teclado del puesto 03, el ratón, la lámpara y el monitor del puesto 04, y el paquete de copias. El recorrido incluyó también la taza, la silla, la alarma, el gabinete, la extinción, el humo, las salidas y el reintento.

El rendimiento, la percepción en visor físico y el manejo manual con XR Device Simulator siguen pendientes de evaluación.
