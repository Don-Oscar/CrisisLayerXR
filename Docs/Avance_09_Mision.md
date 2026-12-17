# Avance 9 · Alarma y salida

Abre **Assets → Scenes → Oficina_XR_Mision_Avance** y pulsa **Play**. Haz clic en **Game**. El panel superior derecho muestra el objetivo actual y el estado de la práctica.

1. Mira hacia la estación de respuesta, detrás del punto de inicio. Usa el botón derecho del ratón para mover la vista. Pulsa **Y** para seleccionar el mando derecho. Apunta al **pulsador amarillo** de la alarma y presiona **G** una vez. La alarma se enciende y su sonido sale desde el panel de la estación.
2. Agarra el tirador del gabinete con **G** y tira hacia ti. Suéltalo y acciona la palanca amarilla hasta ver la luz verde. Suelta la palanca y recoge el extintor. Con el mando seleccionado, **R** alterna entre trasladarlo y girarlo, y **WASD** simula el joystick.
3. Acércate al foco central, apunta a menos de 3 m y mantén **G + clic izquierdo** hasta ver **FOCO CONTROLADO**.
4. Las marcas del piso de las salidas A y B quedan verdes. Cruza cualquiera de las dos y pisa su marca exterior. El panel registra cuál usaste y detiene el sonido de la alarma.

También puedes salir antes. El panel registra la salida y muestra **OBJETIVOS PENDIENTES** con las acciones que quedaron sin hacer. Por ahora se repite el ejercicio saliendo y volviendo a entrar en **Play**.

En el Inspector, **Practice Mission** reúne el pulsador XR, el audio, el gabinete, el foco y los indicadores de las salidas. **Practice Exit** detecta solo al jugador asignado, incluso si cae un objeto dentro de la zona. El audio de la alarma es un efecto sintético original. El panel de objetivos está pensado para el monitor.

La prueba automática está en **Docs → Avance_09_PruebaMision.json**. Registra un cierre temprano en A y un cierre completo en B. El recorrido manual con teclado y ratón y la validación con visor físico quedan pendientes.
