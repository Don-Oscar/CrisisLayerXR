# CrisisLayer XR · Paso 19.4

Abre `Assets/Scenes/Oficina_XR_Interior.unity` en Unity y despliega `Oficina`. Selecciona un objeto y pulsa **F** en la vista Scene para encuadrarlo. Las piezas están guardadas en la escena y se pueden editar antes de pulsar Play.

![Puesto de trabajo en Play Mode](Detalles_19_4/Puesto.png)

## Qué editar en Hierarchy

| Dentro de Oficina | Piezas |
|---|---|
| `05_Mobiliario/Puesto_04/Accesorios` | Teléfono de mesa, portalápices, libreta, documentos, planta y huellas de café. Los otros puestos tienen combinaciones distintas. |
| `12_Interior/Impresión/Poto` | Maceta, plato, borde, tierra, ramas con hojas individuales y tres guías colgantes. |
| `05_Mobiliario/Maceta_A` y `Maceta_B` | Plantas de suelo. |
| `12_Interior/Panel de anuncios` | Corcho, comunicados y chinchetas. |
| `12_Interior/Impresión` | Informes y papeles arrugados del suelo. |
| `07_Incidente_Practica/Papelera y residuos` | Cuerpo de la papelera, trama cruzada, base, aro, papeles de la superficie y 38 residuos interiores. |
| `07_Incidente_Practica/Foco - Documentos/Bandeja de documentos` | Papeles que se dañan con el fuego. |

Busca `Carpeta` o `Caja de archivo` en Hierarchy para localizar los archivadores de la repisa. Para cambiar la posición de un conjunto físico, mueve su raíz. Para cambiar la forma o posición de una pieza, selecciona el hijo. Si cambias mucho el tamaño, revisa también los colliders. Conserva las referencias a los renderizadores de los focos en `BurnDamage` al sustituir piezas.

Las mallas, los materiales y las texturas compartidas están en `Assets/Detalles_19_4`. Cada informe tiene su propio objeto. El diseño impreso forma parte de su textura. Duplica un material si quieres cambiar únicamente una copia.

## Interacción y comprobaciones

Hay ocho accesorios nuevos con agarre XR, tres teléfonos, tres portalápices y dos libretas. El teléfono se mueve con su auricular y el portalápices con sus lápices. Las hojas y los tallos se mueven con su maceta. Los papeles interiores están sujetos al foco de incendio. Los papeles sueltos del suelo se pueden levantar.

La [prueba de Play Mode](Avance_19_4_PruebaDetalles.json) completó 124 comprobaciones en una copia del proyecto. Un interactor XR de prueba levantó, entre otros, un teléfono, un portalápices, una libreta, una planta, un informe y un papel arrugado. Se verificó que los 38 residuos interiores se oscurecen al arder y que el daño se reinicia con la práctica. La prueba automatizada no mide el rendimiento en visor ni sustituye un recorrido manual con mandos reales.

## Zona de impresión

![Zona de impresión](Detalles_19_4/Impresion.png)

| Inicio | Incendio | Foco controlado |
|---|---|---|
| ![Papelera](Detalles_19_4/Papelera.png) | ![Papelera ardiendo](Detalles_19_4/PapeleraArdiendo.png) | ![Residuos carbonizados](Detalles_19_4/PapeleraApagada.png) |

[Planta](Detalles_19_4/Maceta.png) · [Repisa](Detalles_19_4/Estante.png) · [Archivo](Detalles_19_4/Archivo.png) · [Informes](Detalles_19_4/Informes.png) · [Útiles](Detalles_19_4/Utiles.png) · [Mesa](Detalles_19_4/Mesa.png) · [Zona al final](Detalles_19_4/ImpresionFinal.png)
