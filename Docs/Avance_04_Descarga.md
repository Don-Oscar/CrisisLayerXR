# CrisisLayerXR — bloque 4: descarga y carga limitada

## Probar ahora

1. Abre el proyecto nuevo CrisisLayerXR.
2. Abre **Assets/Scenes/Oficina_XR_Avance.unity**.
3. Pulsa Play y haz clic en Game.
4. Selecciona el mando derecho con Y, apunta al extintor y mantén G para sostenerlo.
5. Mientras mantienes G, mantén clic izquierdo para descargar.
6. Suelta el clic: las partículas deben detenerse y la carga dejar de bajar.
7. Vuelve a descargar y suelta G: dejar el objeto también debe detener la descarga.
8. La capacidad inicial es de 18 segundos de descarga acumulada. Al agotarse muestra EXTINTOR VACIO y deja de emitir.
9. Detén Play y vuelve a iniciarlo para recuperar la carga completa. No hay botón de recarga en este bloque.

La alarma sigue siendo provisional y no hay fuego que apagar todavía. No se añadió audio. El efecto es una representación visual del prototipo.

## Qué se añadió

- **Origen_Descarga** dentro de Extintor - Agarrable: marca la posición y dirección de salida de la boquilla. Su eje azul local Z es el sentido de la descarga.
- **Particulas_Descarga**: efecto guardado en la escena, apagado por defecto. Solo se activa al sostener y accionar el extintor.
- **ExtinguisherDischarge**: script en Assets/Scripts. Se conecta a los eventos activated, deactivated y selectExited del XR Grab Interactable. Controla partículas y carga.
- **Indicador_Carga_Extintor**: porcentaje, segundos restantes, barra y una ayuda de controles.
- **Assets/Efectos_Extintor**: textura suave y material URP de las partículas, guardados como assets.

La oficina y el extintor siguen siendo objetos editables fuera de Play. Este bloque se añadió a Oficina_XR_Avance, sin trasladarlo a la escena de edición Oficina_Avance.

## Cómo modificarlo tú

Fuera de Play, selecciona **Oficina > 06_Estacion_Respuesta > Extintor - Agarrable**. En Inspector busca **Extinguisher Discharge**.

- **Capacity Seconds**: duración total de carga, actualmente 18.
- **Nozzle**: referencia a Origen_Descarga.
- **Spray**: referencia al ParticleSystem de descarga.
- **Charge Label / Charge Bar**: referencias del indicador.

Puedes inspeccionar el efecto expandiendo Origen_Descarga. No borres esas referencias. En ParticleSystem, Start Speed cambia la velocidad, Start Size el tamaño y Emission la cantidad de partículas. Mantén Play On Awake desactivado para que no descargue al iniciar. Guarda con Ctrl+S fuera de Play.

El indicador actual es de pantalla para la demostración con monitor. No se presenta como una interfaz espacial validada en un visor físico.

## Qué se verificó realmente

- Compilación en Unity 6000.4.12f1.
- Guardado y reapertura de boquilla, partículas, material, indicador y capacidad de 18 segundos.
- Play Mode real mediante selección manual de XRI y llamadas a los eventos activated/deactivated del objeto.
- Carga inicial completa, reposo sin consumo, sostener sin consumir, partículas y consumo durante activación, parada al desactivar, parada al liberar selección, recogida posterior y agotamiento a cero sin valores negativos.
- Comprobación repetida con un interactor del mando derecho.
- Inspección visual del material de partículas y del indicador mediante un render controlado. Para ese render se colocó temporalmente el objeto delante de la cámara y se simuló el efecto. La pose no se guardó y ese render no acredita una prueba humana.

Los intentos de inyectar teclas en el ejecutor batch no seleccionaron el mando. También hubo un error de compilación en una modificación del ejecutor de pruebas, corregido antes de la validación final. Por eso el resultado final de este bloque se limita a los eventos XRI: **no se declara ejecutada la activación mediante clic físico**. El agarre y movimiento del bloque anterior tienen su registro separado y el usuario comunicó que funcionaban.

Pendiente: prueba manual con teclado y ratón de apuntado, orientación de la boquilla, activación con clic y legibilidad del efecto. No hay detección de impacto, fuego, supresión ni carga profesional modelada.

Resultado detallado: Docs/Avance_04_PruebaDescarga.json dentro del proyecto. Copia de seguridad de la escena anterior y registros: work/discharge-block de este chat. Los auxiliares de preparación y prueba se archivaron fuera de Assets. El script ExtinguisherDischarge permanece porque ejecuta la mecánica.

Siguiente bloque, después de confirmar esta descarga manual: un único foco de fuego localizado que responda al extintor.
