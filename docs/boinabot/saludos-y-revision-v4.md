# BoinaBot: revisión frase a frase y saludos v4

**Dictamen editorial, no configuración de producción.** Fuente: [repertorio v3](https://github.com/axljuega/axljuega.github.io/blob/fccf5e5f9bdb9e34d0d97dd1c5dc7ba673c65c21/data/boinabot_frases.json), blob `87301ea2250448efa7cdfefcfdf2bbd43e877772`. Los números identifican posiciones de esa versión.

- [450 decisiones individuales](revision-frase-a-frase-v3.csv): **41 mantener**, **267 cambiar** y **142 eliminar de la rotación**. Cada fila tiene su línea fuente, motivo y retoque concreto; donde ayuda, incluye una frase lista para probar.
- [Piloto v4 · 12 frases](../../data/editorial/boinabot_piloto_v4.json). No reemplaza `data/boinabot_frases.json` y el bot actual no carga ese archivo candidato.
- «Mantener» conserva la idea o el texto con el contexto indicado. «Cambiar» implica reescribir antes de rotarla; un ajuste de blanco o de condición puede ser más importante que cambiar palabras. «Eliminar» retira de la rotación futura, **no borra el original histórico**.

## Lo que falla con «hola»
En el [selector de menciones de v3](https://github.com/axljuega/axljuega.github.io/blob/fccf5e5f9bdb9e34d0d97dd1c5dc7ba673c65c21/streamerbot/boinacoin/commands/cmd_mention.cs#L98-L150), `hola` no coincide con la etiqueta `saludo` y acaba sorteando las **450 frases**, incluidas 173 marcadas `insulto`, `ban` o `spam`. `gracias` coincide con `ia` por subcadena. Una mención desnuda tampoco debería activar un sorteo. Esto describe el código del repo, no lo que está instalado en un PC concreto.

## Qué probaría en su lugar

1. **Reconocer la ocasión, no palabras sueltas.** Normalizar mayúsculas, tildes y puntuación, quitar únicamente la mención al bot al inicio o al final y reconocer saludos cortos completos: hola, buenas, buenos días, buenas tardes, buenas noches. «Hola, ¿cómo uso el comando?» contiene una pregunta: no activar la bienvenida automática; encaminar la pregunta a la ayuda.
2. **Una bienvenida como máximo por persona en el piloto de la sesión.** Si la anfitriona ya saludó, si es un saludo repetido o si ella está hablando, no pisarla. En ensayo el paso y el veto son manuales. Un «hola» de grupo se usa con invitación; no hay un mensaje por cada «hola» del chat.
3. **Si se habla, bienvenida sin pulla.** «Buenas. Hay sitio en el chat» o «Buenas. Hay sitio en la esquina. La silla cojea, pero es nuestra». La broma recae en la silla o en el bot, no en la persona. Evitar el `@usuario` automático. No inventar que es su primera visita si no lo sabemos.
4. **Sin coincidencia o turno perdido: silencio.** Un agradecimiento no abre otro turno. Si la anfitriona o el chat rematan, si hay veto o si cambia el tema, se tira el mensaje pendiente. El tiempo máximo que se propuso para la espera es ocho segundos como valor inicial de ensayo, no autorización para emitir al cumplirse. La acción que envía solo debe funcionar después de otra comprobación del turno.

### Casos de ensayo editorial
- `@BoinaBot hola`, sin señal de paso → **ESPERAR** como máximo hasta la caducidad; sin salida pública.
- `¡Hola! @BoinaBot`, con paso y sin bienvenida anterior → **HABLAR** una vez.
- `@BoinaBot, buenos días!`, con paso → **HABLAR**.
- `Buenas`, si la anfitriona ya respondió → **PASAR**; `Hola` repetido → **PASAR**.
- `Gracias` / mención sola → **PASAR**.
- `Hola`, mientras habla la anfitriona → **ESPERAR** si el saludo aún puede encajar; si ya hubo remate o veto → **PASAR**.
- `Hola, ¿cómo uso el comando?` → no entra al selector de saludos: ruta de ayuda aparte.
- `Holanda` → no es saludo.

Estos casos se comprobaron contra una reproducción local de las reglas propuestas, no contra Streamer.bot ni Kick. Quedan por validar la integración real, las señales de paso/veto y la caducidad al pasar de ensayo a emisión. No conectar el repertorio v4 al bot que emite hasta completar ese ensayo.
