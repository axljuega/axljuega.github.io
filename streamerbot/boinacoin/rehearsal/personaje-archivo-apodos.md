# BoinaBot en el directo: personaje y Archivo de la Boina

Estado: **ensayo privado**. Esta ficha recoge las decisiones del 13 de diciembre de 2026. No activa ningún disparador ni conecta Kick, Discord, TC, Monica o Hypenosys. Para la copia de cabina, seguir el [README del ensayo](README.md). Para el vocabulario, partir del [repertorio piloto](../../../data/editorial/boinabot_piloto_v4.json) y la [revisión frase a frase](../../../docs/boinabot/revision-frase-a-frase-v3.csv).

## Quién lleva el directo

Lauri es la anfitriona. BoinaBot es un cómplice, no el encargado de rematar cada intervención. Su humor va contra el momento (o contra sí mismo), no contra la persona. Una mención abre una opción; no obliga a contestar. Un primer «hola» puede llevar un saludo local, uno por persona en el ensayo. No añadir una despedida a un veto ni un emoji para quedarse con la última palabra.

- **HABLAR:** hay turno y hay una frase aprobada que aporta. Una sola salida.
- **ESPERAR:** hay como máximo un candidato. En el piloto de saludos el turno caduca a los 8 s.
- **PASAR:** Lauri sigue hablando, ya se ha contestado, cambió el tema, hay veto o ninguna frase mejora el momento. Sin salida.
- **Control de Lauri:** «Dar paso», «Ahora no» y «Ya respondido» llaman a la misma acción de ensayo. El chat no puede activar esos controles. Comprobar el turno de nuevo justo antes de emitir: un veto invalida también cualquier resultado pendiente y la reserva.

## De la Pi al chat, sin frases a medias

Streamer.bot controla el turno. Si más adelante se integra la Pi, solo recibe unas pocas opciones aprobadas del contexto y propone un ID exacto o `PASAR`. El cliente resuelve el ID contra el repertorio, nunca convierte la salida del modelo en texto público. No hay reintento para el mismo turno.

Si se agotan 2 s o el resultado está vacío, es parcial o no corresponde a una opción, usar una frase neutra del contexto **solo si sigue habiendo turno y suena natural**. Ejemplo: «Vale, seguimos con la partida» si Lauri da paso para retomarla. Si no encaja, silencio. Un `PASAR` explícito nunca activa reserva. No encadenar la reserva con una respuesta tardía.

Para levantar la barrera de salida en una sesión posterior: revisar la frase y leerla en voz alta; preparar el mensaje completo antes de enviarlo una vez. Si hay voz, preparar el audio entero antes de reproducirlo. No enviar fragmentos, usar texto libre del modelo ni abrir una salida pública durante el ensayo.

## Archivo de la Boina: una memoria de coñas, no de espectadores

La suscripción normal agradece como hasta ahora. No hace falta pagar para proponer, guardar o participar en una coña. La demo hace tres cosas: enlaza eventos (la idea de TC), recuerda lo que Lauri eligió guardar (la idea de Monica) y deja ver de dónde sale cada relación (la idea de Hypenosys). No usa esos servicios ni sincroniza datos.

Ejemplo: el chat bautiza el pozo como «ascensor» y Lauri lo guarda. Al volver al pozo, llega una suscripción ficticia. Si Lauri da paso y nadie ha rematado aún, el repertorio permite «Esa suscripción va para el mantenimiento del ascensor». Si Lauri ya lo ha dicho, no sale nada. Una suscripción por sí sola no abre turno, ni se toma como consentimiento para crear un perfil.

**Datos mínimos de ensayo:** ID de evento, tipo, momento del ensayo, referencia de escena y, cuando corresponda, relación con una coña guardada. No copiar logs enteros, mensajes privados, audio, vídeo, credenciales ni datos de pago. Usar datos ficticios; no guardar datos reales entre sesiones. Para una versión futura, plantear conservar las coñas del canal aprobadas por Lauri, con opción de retirarlas.

## Carnet de la Boina: apodos en Kick y Discord

BoinaBot puede proponer un apodo nacido de algo que pasó en el directo. Lauri lo revisa primero; la persona acepta antes de que se use públicamente o se guarde. Ejemplo: «Jefa de Ascensores» para quien convirtió la caída al pozo en una coña. No usar apodos humillantes ni basados en rasgos sensibles. No hace falta estar suscrito.

Estados: `propuesto` → `aprobado_por_Lauri` → `aceptado`. Rechazar, retirar o dejar caducar corta el proceso. Retirar elimina el apodo activo y cancela cualquier uso pendiente: sin despedida automática. En Discord, empezar por una ficha voluntaria (no tocar nicks ni roles). No asociar personas por coincidencia de nombre; usar un apodo en otro canal exige que la persona lo confirme allí. No duplicar el anuncio en ambos sitios.

## Pruebas y estado

| Caso | Resultado esperado | Estado |
|---|---|---|
| Primer saludo, veto y caducidad; «gracias» no abre turno | Una bienvenida como máximo; veto o caducidad impiden recuperarla | C# probado con adaptador simulado; instalación real pendiente |
| Selector de la Pi con el pozo y permiso de Lauri | Solo ID aprobado; en la prueba aislada eligió «Servicio exprés. Solo bajada» | Observado una vez; no integrado |
| Lauri marca «Ahora no» mientras espera el modelo | Ni propuesta tardía ni reserva | Pendiente en la cabina |
| Salida inválida o tardía, turno vigente | Reserva del contexto si encaja; si no, silencio | Pendiente de integración |
| `PASAR` explícito, o Lauri ya lo dijo | Silencio; en el segundo caso ni se consulta a la Pi | Segunda situación simulada sin llamar a la Pi; validar en cabina |
| Coña guardada + suscripción ficticia, con y sin turno | Solo se recupera con turno; la alerta de agradecimiento no se duplica | Caso de demo, no implementado |
| Apodo aceptado, rechazado, retirado y confirmación entre canales | Solo uso voluntario; retirada cancela uso; nada se cruza sin confirmación | Casos de demo, no implementados |

Siguiente paso: verificar la copia de Streamer.bot en el PC de Lauri sin emitir. Después simular el Archivo y el Carnet con eventos ficticios; no tocar Kick, Discord ni los sistemas de Hypenosys para esa prueba.
