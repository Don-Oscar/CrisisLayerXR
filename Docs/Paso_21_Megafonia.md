# CrisisLayer XR · Paso 21.1 · Voz de emergencia

La oficina usa un altavoz de techo para que el jugador reciba avisos incluso si está mirando el gabinete. Una sola fuente evita escuchar la misma frase dos veces. El componente lee el incendio y la reserva de oxígeno del juego. Produce voz grabada y funciona sin micrófono ni conexión.

## Dónde se edita

1. Abre `Assets/Scenes/Oficina_XR_Interior.unity`. En Hierarchy busca **Megafonía de emergencia** dentro de **Oficina → 12_Interior → Falso techo**. Selecciónalo y pulsa **F** en Scene. Desde el suelo, mira hacia el centro del techo entre las dos salidas.
2. Despliega el objeto para editar sus 28 piezas. Al mover el objeto principal, el sonido lo acompaña. La posición local es (0,39 m en X, 3,38 m en Y y 0 m en Z).
3. En **Emergency PA**, sustituye cada clip arrastrando un archivo de audio a su campo. Los cuatro WAV están en `Assets/Audio_Orientacion/Megafonia`. Se generaron con la voz sintética Camila de Microsoft en español de Perú, con un filtro de megafonía. Se pueden reemplazar por grabaciones propias.
4. En **Audio Source** puedes ajustar volumen y mezcla espacial. El volumen inicial es 0,90 y la mezcla espacial 0,68. El control general del menú también afecta a la voz.
5. **Signal Gain** deja la sirena y la baliza al 32 % de su volumen durante cada frase. Después recuperan sus valores. El volumen del fuego y de la descarga se mantiene. Para desactivar los avisos, desmarca el componente Emergency PA.

## Qué ocurre en el juego

| Evento real de la partida | Aviso | Tiempo de referencia |
|---|---|---|
| Primeras llamas en los documentos | «Atención. El fuego se ha extendido a los documentos». | 18 s |
| La repisa empieza a arder | «Atención. El fuego llegó a la repisa». | 46 s |
| Reserva amarilla, 45 % | «Atención. Queda poco oxígeno». | 77 s |
| Reserva crítica, 20 % | Dos tonos y «Oxígeno crítico. Evacúa ahora por la salida A o la salida B». | 96 s |

Los tiempos son aproximados y corresponden a una prueba automática sin apagar el incendio. El sistema usa los umbrales de Smoke Exposure y las llamas visibles. El pulsador manual sigue activando la alarma por separado. Los mensajes pueden sonar aunque el jugador haya olvidado pulsarlo.

Cada nivel de prioridad suena como máximo una vez por práctica. La evacuación interrumpe un aviso anterior. Cuando desaparece el peligro o acaba la práctica, la voz se detiene. Al repetir se inicia una secuencia nueva.

## Para mostrarlo en la exposición

«La interfaz de voz es una respuesta del sistema. Cuando la repisa se enciende, el altavoz lo anuncia mientras sigo usando el extintor. Si la reserva llega al 20 %, la orden de evacuación tiene prioridad. La voz funciona en el equipo sin escuchar ni grabar al participante».

Para mostrar el primer aviso, empieza la partida y deja avanzar el fuego unos 18 segundos. Para comprobar la voz con una persona, pídele que repita lo que entendió y que identifique por dónde podría salir. Registra si la alarma tapó alguna palabra. Evalúa el confort con visor físico por separado.
