# Avance 8 · Gabinete y palanca

Abre **Assets → Scenes → Oficina_XR_Mecanismos_Avance**. La estación de respuesta está detrás del punto de inicio. Pulsa **Play**, da foco a **Game** y mira hacia la estación usando el botón derecho del ratón.

1. Selecciona el mando derecho con **Y**. Con un mando seleccionado, **R** alterna entre trasladarlo y girarlo con el ratón, y **WASD** simula el joystick.
2. Apunta al tirador amarillo del gabinete, mantén **G** y tira hacia ti para abrir la puerta. Cuando el rótulo cambie a **2 · TIRA DE LA PALANCA**, suelta el tirador.
3. Agarra la manija amarilla del panel con **G** y tira hacia ti hasta que se encienda la luz verde. El rótulo debe mostrar **LISTO · TOMA EL EXTINTOR**.
4. Suelta la palanca. Debe regresar por acción de su resorte y la luz debe quedar encendida. Ahora puedes recoger el extintor.
5. Acércate al foco, apunta y mantén **G + clic izquierdo** para descargar. Sal y vuelve a entrar en Play para reiniciar la práctica.

La puerta tiene un **Hinge Joint**, con giro entre 0° y 100°. La palanca usa un **Configurable Joint** que bloquea la traslación y deja un eje de giro con resorte. **Joint Handle** convierte el movimiento del punto de agarre XR en un par aplicado al cuerpo físico. En la jerarquía, ambos mecanismos están en **Oficina → 10_Gabinete_y_Palanca**. Los umbrales por defecto del componente **Cabinet Sequence** son 52° de apertura y 30° de recorrido de la palanca.

El registro **Docs → Avance_08_PruebaMecanismos.json** describe la prueba en Play Mode con un interactor de prueba. La prueba manual con teclado y ratón y la prueba en un visor quedan pendientes.
