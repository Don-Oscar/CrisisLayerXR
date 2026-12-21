# CrisisLayer XR · Paso 20.3 · Fluidez de la descarga

Para la demostración en la computadora de prueba se eligió **Direct3D 11 en Windows**. Se conservan el perfil PC, la resolución de prueba de 1920 × 1080, la física y los efectos. El proyecto fuente mantiene la configuración original del Editor y de XR.

## Comparación sin grabar el Profiler

| Estado | FPS DX12 | FPS DX11 | P95 DX12 (ms) | P95 DX11 (ms) |
|---|---:|---:|---:|---:|
| Sin incendio | 105,28 | 117,88 | 12,46 | 11,12 |
| Papelera encendida | 87,91 | 99,28 | 16,23 | 11,98 |
| Tres focos con humo | 78,35 | 83,42 | 18,56 | 14,52 |
| Descarga sobre la repisa | 74,59 | 81,85 | 19,49 | 14,43 |

Al descargar el extintor, 215 de 957 intervalos con DX12 y 8 de 1 049 con DX11 superaron 16,67 ms. La proporción bajó del 22,47 % al 0,76 %. El P95 indica el tiempo que no superó el 95 % de los intervalos. La referencia de 16,67 ms corresponde a 60 FPS en PC y no constituye un criterio de confort en visor.

## Dónde se empleó el tiempo

En las trazas de DX12, los intervalos por encima de esa referencia duraron en promedio 18,38 ms frente a 12,41 ms. El marcador DXGI.WaitOnSwapChain del hilo principal pasó de 1,97 a 7,22 ms. La física 3D pasó de 0,31 a 0,45 ms y la lógica del extintor de 0,11 a 0,09 ms. La espera para presentar la imagen fue la principal diferencia observada. Esto no identifica por sí solo una causa de hardware o de controlador.

Con DX11 la espera de ese marcador fue inferior a 0,01 ms de media en ambos grupos. Persistieron intervalos lentos. En DX11, una de las pasadas con grabación detallada obtuvo 67,75 FPS. Conviene separar estas trazas de los resultados de juego sin grabación.

## Cómo se verificó

- Unity 6000.4.12f1, compilación de desarrollo, perfil PC, Windows 11, Ryzen 5 5600H, RTX 3050 Laptop, XR Device Simulator, cámara fija y VSync desactivado.
- Se usó un solo ejecutable de medición con las dos API en orden DX12, DX11, DX11 y DX12. La escena se recargó para cada uno de los cuatro recorridos de cada serie.
- Los recorridos 1 y 4 aportaron 32 ventanas normales de las cuatro fases. Los recorridos 2 y 3 aportaron ocho descargas con el Profiler y se analizaron únicamente en esa fase. Un contador gráfico faltó en la oficina sin fuego del recorrido 3 de la última serie, fuera de las ventanas analizadas.
- Se analizaron 11 263 intervalos de juego, incluidos 1 922 de descarga con traza. Cada ventana duró unos 3,2 segundos a velocidad normal. Solo se aceleró parte de la espera previa al estado crítico.
- Cada intervalo corresponde al tiempo entre dos muestras consecutivas de LateUpdate. Los marcadores delimitan la misma ventana en la línea temporal. Se recortó cada muestra al intervalo de tiempo correspondiente. Los tiempos de marcadores anidados o de distintos hilos no se suman. La diferencia máxima entre los dos relojes fue de 0,23 ms.
- En la descarga se exigieron tres llamas activas, humo y neblina, estado crítico, partículas del agente, consumo de carga, impacto sobre la repisa y simulador activo. Se verificaron la posición, el ángulo y la geometría. El extintor aparece separado del mando en las capturas porque el interactor programado mantiene la boquilla a dos metros del objetivo.
- La comparación se hizo en una copia instrumentada. La demo usa los scripts originales del paso 20.2 sin los marcadores de medición. Queda pendiente comprobar el recorrido manual completo, la respuesta háptica física y el rendimiento en visor.

## Para la exposición

«Probamos la misma escena con dos opciones gráficas de Windows. El Profiler mostró que, cuando se notaban pausas, el juego pasaba más tiempo esperando para presentar la imagen. Mantuvimos el humo y las partículas. Con Direct3D 11, la proporción de intervalos por encima de 16,67 milisegundos bajó del 22,47 % al 0,76 % durante la descarga. Es el resultado de esta PC en el simulador.»
