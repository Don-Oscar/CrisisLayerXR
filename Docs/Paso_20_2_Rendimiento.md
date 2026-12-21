# CrisisLayer XR · Rendimiento del incendio y el extintor

El objetivo fue reducir el trabajo repetido sin cambiar la calidad visual ni la edición de las piezas en la escena Oficina_XR_Interior.

## Qué se cambió

- **ExtinguisherDischarge** conserva el texto cuando la carga y la capacidad siguen iguales. Durante la descarga, la barra sigue la carga exacta y solo se reemplaza el texto cuando cambian el porcentaje o los segundos visibles.
- **LocalizedFire** conserva la configuración de emisión, tamaño y velocidad mientras la intensidad siga igual. La luz sigue parpadeando y los bordes siguen respondiendo al calor.
- **BurnDamage** evita recalcular rotaciones definitivas y reenviar marcas y tintes idénticos. Las brasas siguen reaccionando al calor y a la posición de cada papel.

La actualización conserva la detección del impacto en cada fotograma de descarga. Las mallas y los objetos siguen separados. La escena, los materiales y los ajustes de renderizado permanecen intactos.

## Resultados de la comparación

A representa el código original y B el optimizado. Cada dato compara dos versiones de la misma compilación de prueba. Los promedios de FPS usan el total de fotogramas dividido entre el tiempo acumulado. P95 es el tiempo que no supera el 95 % de los fotogramas.

| Estado de la oficina | FPS A | FPS B | P95 A (ms) | P95 B (ms) | Mediana de las tres tareas A → B (µs) |
|---|---:|---:|---:|---:|---:|
| Sin fuego | 106,81 | 106,05 | 12,23 | 12,63 | 30,60 → 3,60 |
| Papelera encendida | 86,57 | 89,19 | 17,85 | 16,26 | 147,80 → 103,70 |
| Tres focos y humo crítico | 78,66 | 80,52 | 17,74 | 17,64 | 290,35 → 199,00 |
| Descarga sobre la repisa | 76,55 | 76,49 | 18,37 | 18,36 | 261,85 → 218,60 |

Las tres tareas juntas consumieron menos tiempo en cada uno de los cinco pares por estado. En el incendio crítico, el tiempo mediano por fotograma de estas tareas bajó un 31,5 %. En la descarga bajó un 16,5 % y la asignación media de memoria administrada del ejecutable pasó de 530,9 a 392,4 bytes por fotograma. Esta cifra describe memoria temporal asignada, no uso total de RAM.

En la descarga, el porcentaje de fotogramas por encima de 16,67 ms aumentó de 20,72 % a 23,23 %. El promedio de FPS cambió muy poco. Los resultados muestran una mejora local y no permiten concluir que el juego sea más fluido en todos los escenarios.

## Cómo se midió

Unity 6000.4.12f1, Windows, compilación de desarrollo con XR Device Simulator activo, perfil PC, 1920 × 1080, VSync desactivado y cámara fija. Se usaron marcadores de Unity Profiler y se registraron tiempos con Stopwatch alrededor de las tareas en las dos versiones. La columna de las tres tareas representa la mediana de su suma en cada fotograma. Los marcadores del chorro y la atmósfera se analizan aparte para evitar contar dos veces el tiempo de las llamas.

Se hicieron dos series de seis recorridos automáticos con orden A, B, B, A, A, B. En el último par de la primera serie faltaron contadores de renderizado y la geometría de la descarga cayó de unos 1,37 millones de triángulos a unos 363 mil. Se excluyó el par completo. El control de geometría usa una tolerancia del 3 % en la mediana por fase respecto a la referencia 20.1. Los cinco pares restantes aportaron 40 mediciones de unos 3,2 segundos a velocidad normal y 11 235 fotogramas. Solo se aceleró parte de la espera previa al incendio crítico.

Se comprobaron el estado de cada fase y la carga indicada. Una ejecución adicional en Play Mode con el código optimizado superó las 151 comprobaciones automáticas de la prueba de regresión, incluidas propagación, enfriamiento de los papeles, interacción programada, salidas y reinicio. La escena conserva la misma huella SHA-256 que la del paso 20.1.

Los resultados históricos de 20.1 proceden de otra ejecución. La referencia para calcular mejoras es A de esta misma prueba. No se ha medido la experiencia manual, el confort ni el rendimiento en Meta Quest.

## Siguiente prueba propuesta

Capturar en Timeline del Profiler los fotogramas lentos de la descarga y comparar su física, procesamiento de entrada, trabajo del hilo principal, renderizado y esperas con fotogramas normales de la misma fase. Aislar una causa antes de ajustar efectos u otros sistemas.
