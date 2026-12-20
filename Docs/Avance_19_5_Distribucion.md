# CrisisLayer XR · 19.5 · Distribución de la oficina

Abre `Assets/Scenes/Oficina_XR_Interior.unity`. En la vista Scene puedes seleccionar una pieza de Hierarchy y pulsar **F** para encuadrarla. Todo queda guardado en la escena antes de pulsar Play.

![Vista del área de impresión](Distribucion_19_5/Centro.png)

## Recorrido

Desde la estación de respuesta, mira hacia el pasillo entre los dos puestos centrales. A la izquierda queda la silla con la prenda sobre el respaldo. Al fondo verás la bandeja de documentos, la papelera y la impresora. El marco A conduce a la izquierda y el B a la derecha. Cruza el marco y sigue la flecha hasta la salida lateral para registrar la evacuación. Los dos marcos conducen al pasillo interior de archivo.

![Distribución vista desde arriba con la estación abajo y el archivo arriba](Distribucion_19_5/Plano.png)

## Editar la escena

Las rutas siguientes parten de `Oficina`. Mueve la raíz de cada puesto para mantener su mobiliario unido. Selecciona un hijo para modificar una pieza concreta.

| Ruta en Hierarchy | Contenido |
|---|---|
| `05_Mobiliario/Puesto_04` | Puesto central izquierdo. La prenda está en `Silla/Respaldo/Prenda sobre el respaldo`. |
| `05_Mobiliario/Puesto_02` | Puesto central derecho. Ambos puestos centrales tienen `Accesorios/Panel lateral de fieltro` con cerco y pinzas independientes. |
| `05_Mobiliario/Puesto_01` y `Puesto_03` | Puestos próximos a la estación. |
| `12_Interior/Paso interior A` y `Paso interior B` | Tabique lateral, marco abierto, umbral, jambas, perfiles, caja de la señal, letras y flecha. |
| `12_Interior/Archivo A` y `Archivo B` | Mobiliario del pasillo. Las plantas están en `05_Mobiliario/Maceta_A` y `Maceta_B`. |
| `01_Suelo/Huellas y contacto` | Marcas de los puestos, las sillas y los dos accesos. Si desplazas un mueble, ajusta también su marca. |
| `12_Interior/Falso techo` | Luminarias 02, 05 y 08 sobre la zona de trabajo y los accesos. |
| `03_Salidas/Salida_B/SALIDA B/Letras en relieve` | Letras del rótulo de salida lateral. La salida A tiene la misma estructura. |

Cada letra visible es un objeto con malla propia o compartida en `Assets/Distribucion_19_5`. Los renderizadores del texto plano anterior están desactivados para evitar que se vea a través de la pared. La edición por piezas no añade agarre XR a las paredes ni a los rótulos.

## Validación

La [prueba automatizada de Play Mode](Avance_19_5_PruebaDistribucion.json) completó 138 comprobaciones en una copia del proyecto. Se desplazó el CharacterController por 14 puntos entre el gabinete, la alarma, la zona de descarga y los dos accesos. Se comprobó por separado el cruce de las zonas de salida. El interactor XR de prueba utilizó el extintor sobre los tres focos y se comprobaron la derrota por humo y el reinicio.

La prueba usa movimientos programados y posiciones controladas de la boquilla. Quedan pendientes el recorrido manual con el simulador, la percepción háptica y la medición en visor físico.

[Entrada](Distribucion_19_5/Entrada.png) · [Silla](Distribucion_19_5/Silla.png) · [Puesto derecho](Distribucion_19_5/Derecha.png) · [Pasillo](Distribucion_19_5/Pasillo.png) · [General](Distribucion_19_5/General.png) · [Estación](Distribucion_19_5/Estacion.png) · [Incendio](Distribucion_19_5/Fuego.png) · [Final](Distribucion_19_5/Final.png)
