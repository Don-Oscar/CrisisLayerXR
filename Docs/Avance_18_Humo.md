# Avance 18 · Incendio extendido y derrota por humo

Abre [Oficina_XR_Interior](../Assets/Scenes/Oficina_XR_Interior.unity) y pulsa **Empezar práctica**. El panel de oxígeno arriba a la izquierda representa una reserva de juego. Sus porcentajes y tiempos son parámetros de la simulación.

## Tres formas de probar el cambio

1. **Control temprano.** Activa la alarma, abre el gabinete y baja la palanca. Usa el extintor sobre la papelera y los documentos. Si ambos focos se apagan antes de la propagación a la repisa, quedan dos objetivos de incendio. La reserva deja de bajar cuando se apaga el último foco.
2. **Propagación.** Deja que el incendio crezca. Las llamas alcanzan la repisa al cabo de unos 45 segundos sin intervención. Entonces el panel cuenta tres focos. Puedes apuntar a la zona central del borde de la repisa, entre las carpetas y las cajas. Si sales por A o B en estado crítico con fuego activo, el resultado indica evacuación preventiva.
3. **Derrota.** Mantén la práctica abierta sin apagar los focos ni cruzar una salida. La barra cambia a ámbar al 45 % y a rojo al 20 %. Al llegar a cero aparece «Perdiste». **Reintentar** vuelve a la práctica directamente. **Volver al menú** permite empezar desde el inicio. También se asignó Enter a reintentar.

## Piezas y ajustes en Hierarchy

Selecciona cada objeto antes de pulsar Play. Para encuadrar piezas 3D pulsa F sobre la vista Scene. Los ajustes se guardan desde Inspector.

| Objeto | Ajuste |
| --- | --- |
| Indicador_Carga_Extintor → Oxígeno | Smoke Exposure controla consumo, colores y umbrales. Los pulmones, título, porcentaje y barra son elementos individuales. |
| Oficina → 07_Incidente_Practica → Foco - Repisa | Localized Fire controla la exposición necesaria para encenderse, el crecimiento y las llamas. El colisionador define el objetivo. |
| Oficina → 07_Incidente_Practica → Foco - Apuntar aqui | Fire Atmosphere controla la acumulación de humo, la densidad de la niebla, la atenuación de lámparas y la disipación. |
| Oficina → 07_Incidente_Practica → Neblina acumulada | Sistema de partículas situado sobre el área de impresión. |
| Oficina → 07_Incidente_Practica → Balizas de emergencia | Luces y carcasas vinculadas a la alarma. |
| Pantallas_de_Practica → Derrota por humo → Tarjeta | Título, motivo, resumen, icono y dos botones. El panel empieza desactivado. Para previsualizarlo, activa el panel, oculta Inicio y luego restaura esos dos estados antes de guardar. |

La repisa es una zona de incendio fija. Sus llamas se extienden a lo largo del estante y se apagan como un solo foco. Mover una caja no traslada el incendio. El humo combina partículas con niebla exponencial. El simulador no calcula la composición del aire.

## Evidencia

[Prueba automática en Unity](Avance_18_PruebaHumo.json). En la prueba sin extinción la reserva llegó a cero a los 109,9 segundos de simulación. El tiempo varía con la propagación, la intervención y la posición en la sala. El ensayo usa botones de la interfaz, un interactor XR de prueba y la boquilla colocada a dos metros de cada objetivo. Las imágenes se obtuvieron con una cámara de revisión y los paneles de la escena. Unity redujo la resolución de las sombras de luces adicionales para que cupieran en el atlas. Quedan pendientes la prueba manual con el simulador, la verificación en visor y la medición de rendimiento.

[Alerta al 35 %](Critico/18_01_Alerta.png) · [Estado crítico al 12 %](Critico/18_02_Critico.png) · [Pantalla de derrota](Critico/18_03_Derrota.png)


## Detalles de combustión

Cada zona de incendio tiene un componente **Burn Damage** en su propio grupo. En Hierarchy puedes cambiar la posición del hollín, la orientación de las hojas y las partículas. La velocidad del daño, el enfriamiento, el radio de alcance y el color carbonizado se ajustan en Inspector.

- **Foco - Apuntar aqui → Residuos y hollín** incluye recortes de papel y manchas de pared y alfombra.
- **Foco - Documentos → Bandeja de documentos → Hojas en combustión** contiene las hojas curvadas y los fragmentos. Las marcas en la madera están en **Mueble de clasificación**.
- **Foco - Repisa → Carbonización de repisa** controla el hollín y el oscurecimiento de cajas y carpetas. Los objetos que se apartan del foco conservan el daño acumulado. Los recortes que vuelan son partículas visuales.

Los materiales y las mallas se encuentran en [Combustion_18](../Assets/Combustion_18). Al bajar la intensidad se enfrían los bordes y quedan superficies quemadas. Al reintentar, la escena recupera el estado inicial.

[Hojas ardiendo](Critico/Detalle_Hojas.png) · [Repisa encendida](Critico/Detalle_Repisa.png) · [Zona apagada](Critico/Detalle_Apagado.png) · [Repisa apagada](Critico/Detalle_Repisa_Apagada.png)
