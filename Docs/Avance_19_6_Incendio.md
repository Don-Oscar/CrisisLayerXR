# CrisisLayer XR · 19.6 · Fuego, humo y carbonización

Abre `Assets/Scenes/Oficina_XR_Interior.unity`. En **Hierarchy** despliega `Oficina/07_Incidente_Practica` y selecciona uno de los tres focos. Todo el montaje queda guardado en la escena.

![Papelera y documentos en llamas](Incendio_19_6/Centro.png)

## Edición

| Objeto | Qué puedes editar |
|---|---|
| `Foco - Apuntar aqui/Frente de llama` | 11 piezas de la papelera, incluidas dos columnas, fuego sobre los papeles y dos halos. |
| `Foco - Documentos/Frente de llama` | 10 piezas sobre las hojas, la portada, el canto y la esquina del mueble. |
| `Foco - Repisa/Frente de llama` | 21 piezas entre los archivadores, las cajas y el borde de madera. |
| `Papelera y residuos/Residuos interiores` | 38 papeles individuales conectados al daño de la papelera. |
| `Foco - Documentos/Bandeja de documentos` | Hojas con impresión, bordes curvos y recortes que se desprenden. |
| `Oficina/12_Interior/Impresión` | Carpetas, cajas y repisa. El calor recibido depende de la distancia al foco. |

Selecciona una llama y pulsa **F** en Scene. Activa **Gizmos** para ver su volumen de referencia sin Play. Ajusta su posición, rotación y escala en Transform. En **Fire Detail**, `Threshold` indica con qué intensidad del foco aparece la pieza, `Seed` cambia la forma del remolino y `Speed` controla la velocidad. Las llamas se ven animadas durante la práctica. El menú de inicio las mantiene apagadas.

El humo, las chispas y los recortes usan sistemas de partículas. Cada emisor tiene su propio objeto. Las partículas individuales son temporales. El nombre histórico `Llamas` identifica ahora el emisor de pavesas y sigue siendo la referencia espacial del foco. Mueve las piezas de `Frente de llama` si quieres cambiar solo la apariencia. Conserva la alineación con el volumen de extinción.

En `Burn Damage` se ajustan color e intensidad de las brasas, tiempo de enfriamiento y superficies afectadas. Los materiales compartidos y las mallas están en `Assets/Incendio_19_6`. Duplica un material para cambiar solo una pieza.

## Desarrollo de la práctica

| Primer humo | Dos focos | Propagación a la repisa |
|---|---|---|
| ![Humo](Incendio_19_6/Humo.png) | ![Detalle de los dos focos](Incendio_19_6/Focos.png) | ![Repisa](Incendio_19_6/Propagacion.png) |

![Práctica avanzada con tres focos](Incendio_19_6/Critico.png)

Al extinguir un foco se detienen las lenguas de fuego y su luz. Las brasas pierden intensidad y las superficies conservan el hollín hasta reiniciar. Los tiempos de propagación y las reglas de oxígeno permanecen iguales. La combustión es un efecto visual de la práctica, sin cálculo de dinámica de fluidos.

![Después de apagar los tres focos](Incendio_19_6/Final.png)

## Comprobaciones

La [prueba de Play Mode](Avance_19_6_PruebaIncendio.json) realizó 151 comprobaciones automatizadas en una copia del proyecto. Incluye el encendido y apagado de los grupos de llamas, la emisión y el enfriamiento de los 38 papeles interiores, el uso del extintor con un interactor XR programado, rutas a las salidas, derrota por humo y reinicio. Las capturas se tomaron desde cámaras de prueba en Unity. Quedan pendientes la prueba manual con el simulador y la evaluación del rendimiento y confort en visor.

[Encendido](Incendio_19_6/Encendido.png) · [Papelera](Incendio_19_6/Cesto.png) · [Bandeja](Incendio_19_6/Bandeja.png) · [Extinción parcial](Incendio_19_6/Parcial.png) · [Repisa](Incendio_19_6/Repisa.png) · [Papelera fría](Incendio_19_6/CestoFinal.png) · [Papeles quemados](Incendio_19_6/BandejaFinal.png) · [Archivo tras el incendio](Incendio_19_6/RepisaFinal.png)
