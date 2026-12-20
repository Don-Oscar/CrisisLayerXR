# Paso 19.1 · Acabados e iluminación de la oficina

Abre `Assets/Scenes/Oficina_XR_Interior.unity` en Unity 6000.4.12f1. En **Hierarchy** despliega **Oficina → 12_Interior → Impresión**. Selecciona **Tabique**, coloca el cursor sobre **Scene** y pulsa **F** para encuadrar la pared. Activa la iluminación de escena con el icono del sol. Puedes modificar las piezas con Play detenido.

![Zona de impresión en Unity](Oficina_19_1/19_Oficina.png)

## Dónde editar

Todas las rutas parten de **Oficina**. Usa el Inspector para cambiar el tamaño, el color o la posición.

| Rama en Hierarchy | Qué contiene |
| --- | --- |
| 01_Suelo → Suelo_Principal_16x14 | Moqueta modular. El suelo conserva un solo collider. El patrón de las losetas se ajusta con Tiling en el material. |
| 01_Suelo → Huellas y contacto | Marcas de paso, zonas de rodadura y sombras suaves que se pueden mover u ocultar por separado. Si desplazas un mueble fijo, mueve también su marca. |
| 02_Paredes → Rodapiés y perfiles | Remates y perfiles del perímetro. Los dos zócalos laterales originales siguen en 04_Detalles. |
| 03_Salidas → Salida_A o Salida_B | Marco, travesaño, fondo verde y texto. Los objetos Cruce_Salida conservan la lógica de evacuación. |
| 12_Interior → Impresión | Tabique de altura completa, zócalo, remate y acabados. Cada roce y cada pieza de la toma doble se pueden seleccionar. El tabique tiene colisión. |
| 12_Interior → Panel de anuncios | Tablón y comunicados en la pared de impresión. |
| 12_Interior → Falso techo | Placas, detector decorativo y nueve luminarias. Cada luminaria agrupa el cerco, los biseles, el difusor, tres tubos y su luz. La de impresión lleva su nombre. |
| 05_Mobiliario → Puesto_01 a Puesto_04 → Accesorios | Luz del flexo y separador de fieltro. |

Los materiales y mapas están en `Assets/Oficina_19_1`. Los mapas de color, normales y canales controlan el aspecto del yeso, el roble, la moqueta, la fibra mineral y la tapicería. Los canales verde y alfa contienen la oclusión y la suavidad. Duplica un material antes de cambiarlo si quieres variar una sola pieza. Las juntas del suelo y del techo son texturas. Las manchas, molduras y demás detalles independientes son objetos de la escena. El detector es decorativo y no activa la alarma.

## Comprobación

[Informe automatizado de Play Mode](Avance_19_1_PruebaOficina.json) · [Vista general](Oficina_19_1/19_Sala.png) · [Incendio](Oficina_19_1/19_Incendio.png) · [Humo](Oficina_19_1/19_Humo.png) · [Focos controlados](Oficina_19_1/19_Controlado.png)

Se ejecutó el recorrido automatizado en una copia del proyecto, con interactor de prueba. Incluyó gabinete, extintor, incendio, oxígeno, derrota, reintento y salidas. Se comprobó con una cápsula de 0,30 m de radio que hay espacio a ambos lados del tabique entre Z 3,05 y 4,85. Las capturas usan cámaras temporales de revisión. El simulador conserva su propia cámara.

Quedan pendientes el recorrido manual con XR Device Simulator, la prueba física con visor y mandos, y las mediciones de rendimiento. El modelado detallado de los puestos corresponde al siguiente paso.
