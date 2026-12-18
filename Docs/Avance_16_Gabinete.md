# Avance 16 · Estación de respuesta y objetos móviles

La escena sigue siendo [Oficina_XR_Interior](../Assets/Scenes/Oficina_XR_Interior.unity). La estación y las piezas de la oficina están guardadas en la escena y se pueden seleccionar antes de pulsar Play.

## Cómo editar

En **Hierarchy**, expande **Oficina → 10_Gabinete_y_Palanca → Gabinete_Extintor**. Selecciona una pieza y pulsa **F** con el cursor sobre Scene.

| Grupo | Piezas y función |
| --- | --- |
| Marco | Fondo, repisa, laterales, revestimiento, luz interior, soportes y tornillos. |
| Puerta_con_bisagra | Marco de puerta, juntas, cristal, dos bisagras, placa, manija tubular y etiqueta. Hoja y Tirador_amarillo conservan la colisión y el punto de agarre. |
| Extintor - Agarrable → 01 Depósito | Botella, collarín, unión, base de caucho y cincha. |
| 02 Identificación | Etiqueta de polvo ABC, cabecera, letras y referencia. |
| 03 Válvula | Asa fija, gatillo móvil, pivote, seguro automático, anilla y precinto. |
| 04 Indicador de carga | Esfera, bisel, marcas y aguja. El dial representa el porcentaje de agente que queda en el juego. |
| 05 Manguera | Cinco tramos de caucho y dos soportes. Cada tramo es una malla seleccionable. |
| 06 Boquilla | Adaptador, anillos, difusor y origen de descarga. El chorro y su sonido siguen este grupo. |

El mecanismo de la palanca permanece en **10_Gabinete_y_Palanca → Panel_de_practica**. Para cambiar solo la apariencia, edita las piezas visibles y conserva los pivotes de la puerta y la palanca. Al mover una pieza con colisión independiente, revisa su contorno en el Inspector.

## Recorrido breve

1. Activa la alarma y abre el gabinete con el tirador amarillo.
2. Baja la palanca y sujeta el extintor. El seguro se retira al primer agarre, sin añadir una acción a la demo.
3. Acciona la descarga. El gatillo se inclina y la aguja sigue el nivel de carga. Al soltar, el gatillo vuelve a su posición y el seguro permanece retirado.
4. Controla el foco y cruza la salida. **Repetir práctica** restaura la escena.

## Objetos sueltos

En **05_Mobiliario**, los objetos de cada puesto se mueven como unidades. Por ejemplo, el monitor se mueve junto con la base y la pantalla. Los archivadores conservan su ficha y su anilla. Las sillas se pueden empujar. En **12_Interior**, prueba también las cajas y los documentos de la zona de impresión.

Los muebles empotrados, los tableros, los aparatos instalados y el foco de incendio conservan su posición. Las tazas se rompen. Los demás objetos móviles pueden caer y chocar sin desarmarse. Los papeles ligeros no bloquean al jugador.

[Prueba de Play Mode](Avance_16_PruebaGabinete.json) · [Control visual del extintor](../Assets/Scripts/ExtinguisherDetails.cs) · [Objetos móviles](../Assets/Scripts/OfficeProp.cs)

El ensayo automatizado utiliza un interactor de prueba y coloca el extintor a dos metros del foco. Quedan pendientes la manipulación manual, las pruebas con visor y el rendimiento tras el rediseño.


## Qué se verificó

Unity volvió a abrir la escena guardada y contó 201 piezas con malla independientes dentro del gabinete, incluido el extintor. En Play Mode se comprobaron la configuración y la estabilidad inicial de los 81 objetos sueltos. Las pruebas de movimiento individuales se hicieron con una silla y un teclado. También se comprobó que el extintor permanece vertical al abrir la puerta y que se puede completar la práctica y repetirla.

La manguera acompaña al extintor como una unidad. La aguja representa la reserva simulada y el seguro se retira automáticamente. Estas simplificaciones mantienen breve el recorrido.

## Capturas durante la prueba

![Estación de respuesta](Estacion/Estacion.png)

[Ver la puerta cerrada](Estacion/GabineteCerrado.png) · [Ver el gabinete abierto](Estacion/GabineteAbierto.png)

![Detalle del equipo](Estacion/Equipo.png)
