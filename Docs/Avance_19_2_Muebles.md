# Paso 19.2 · Escritorios y sillas

Abre `Assets/Scenes/Oficina_XR_Interior.unity`. Con Play detenido, despliega **Oficina → 05_Mobiliario → Puesto_04**. Selecciona **Silla** y pulsa **F** con el puntero sobre **Scene**. Este puesto tiene la prenda doblada sobre el respaldo. Usa el icono del sol para ver la iluminación de la oficina.

![Puesto 04 en Unity](Mobiliario_19_2/Puesto.png)

## Piezas editables

Los cuatro puestos están guardados en la escena. Selecciona una pieza desde **Hierarchy** y ajusta su Transform, su material o su visibilidad en **Inspector**.

| Ruta desde Puesto_01 a Puesto_04 | Detalles |
| --- | --- |
| Tablero | Cubierta con esquinas redondeadas, canto, bastidor y pasacables |
| Pata_… y Estructura inferior | Montantes, niveladores, tornillos, travesaños y bandeja de cableado |
| Accesorios → Separador | Panel de fieltro, cerco y pinzas |
| Accesorios → Cajonera → Cajón 1, 2 o 3 | Frente, tirador, soportes, ficha y cerradura en el cajón superior |
| Silla → Asiento | Cojín, ribete y concha inferior |
| Silla → Respaldo | Malla curva, marco, perfil interior y soporte lumbar |
| Silla → Brazo derecho o Brazo izquierdo | Apoyo de vinilo, soporte, guía y botón |
| Silla → Base con ruedas → Radio y rueda 1 a 5 | Radio, eje, horquilla, rodillos dobles y buje |
| Silla → Ajuste de altura | Placa inferior, mástil, pivote, varilla y palanca |
| Puesto_04 → Silla → Respaldo → Prenda sobre el respaldo | Tejido, bordes y dobladillo. Desactiva el grupo para retirarla. |

![Detalle de la silla](Mobiliario_19_2/Silla.png)

## Cómo conservar el funcionamiento

- Para recolocar el escritorio completo, mueve la raíz del puesto. Para desplazar la silla sola, mueve **Silla**. Los accesorios del escritorio son objetos hermanos del tablero. Si alteras su altura, tendrás que recolocarlos. La cara superior está a 0,875 m del piso.
- Cada silla mantiene un Rigidbody y seis colisionadores simplificados. El agarre y la respuesta a los empujes corresponden a la silla completa. Los cajones, ruedas, mecanismo de altura y prenda son detalles visuales editables sin movimiento independiente durante la práctica.
- En `Assets/Mobiliario_19_2` están las mallas y los materiales compartidos. Duplica un material y arrástralo a una pieza para cambiar su acabado de manera individual. Las vetas, la trama y las marcas de desgaste forman parte de los materiales.

[Detalle de la cajonera](Mobiliario_19_2/Cajon.png) · [Puesto 02](Mobiliario_19_2/VistaIzq.png) · [Detalle del respaldo](Mobiliario_19_2/Tejido.png)

## Comprobaciones

El [informe de Play Mode](Avance_19_2_PruebaMuebles.json) recoge las pruebas automatizadas realizadas sobre la copia de trabajo de Unity. Se verificó la estructura de los cuatro puestos al cargar la escena. La prueba de empuje se realizó en la silla del puesto 03. También se comprobó el teclado, la interacción de la taza con el tablero y el recorrido de la práctica.

Quedan pendientes la revisión manual con XR Device Simulator, la prueba con visor y mandos físicos y la medición del rendimiento.
