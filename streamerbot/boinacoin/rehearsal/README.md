# Piloto v4 · selector de menciones y saludos

Versión de ensayo para duplicar la acción en Streamer.bot, sin tocar la acción actual del directo. El script `commands/cmd_mention.cs` ya no baja el repertorio v3 ni sortea 450 respuestas. Solo admite saludos completos; un agradecimiento o una mención sola no abren turno. Una pregunta acompañada de saludo no la intercepta este piloto. Se guarda una sola bienvenida durante ocho segundos, y una bienvenida aprobada por ID en cada ensayo. La única frase de salida coincide con `V4-H01` del catálogo candidato; las otras frases siguen como propuestas, fuera de este piloto.

## Diseño y siguientes pruebas

El [personaje, Archivo de la Boina y apodos](personaje-archivo-apodos.md) recoge las reglas de turno, la selección cerrada de frases, el silencio ante la duda y la demo de memoria para Kick y Discord. Distingue lo que ya se comprobó de lo que aún no está integrado. No cambia el comportamiento de este piloto ni habilita salida pública.

[Prueba privada de la Pi por Tailscale](pi-tailscale.md): puente de ensayo para una escena ficticia; no sustituye la acción local ni está conectado al chat.

## En la cabina, fuera de directo

1. Duplica la acción de menciones en el grupo de ensayo. Quita sus subacciones de envío, audio y modificaciones; **no** dupliques la acción activa con su trigger habilitado.
2. En la copia pon el nuevo `cmd_mention.cs` y valida su compilación en Streamer.bot. Si quieres que reconozca «hola» sin mencionar, configura el trigger de chat general solo en la copia de prueba, manteniendo aislada la acción de producción.
3. Ejecuta esa misma acción para todos los eventos, para que compartan el candidato pendiente. Acciones locales independientes fijan el argumento `boina_control` y llaman a la acción compartida: `paso`, `ahora_no`, `ya_respondido`, `cambio_tema` o `reset`. No copies el argumento `message` a esas llamadas de control. Nunca asignes `boina_control` desde mensajes, texto de comandos ni datos externos. No hay detección automática de voz o remates: alguien de la cabina marca el veto o el cierre.
4. Mirad el log de ensayo: saludo → ESPERAR; paso a tiempo → HABLAR (solo log); «Ahora no» y luego paso → PASAR; «gracias» → PASAR; caducidad a 8 s → PASAR. Repetir saludo del mismo usuario no produce otra bienvenida hasta reiniciar el ensayo.
5. El script no envía a Kick, no habla, no toca saldo ni modera y no registra chat crudo. Solo acoplar una salida real como paso aparte, después de que Lauri valide el ensayo. Para volver atrás, desactivar la acción de ensayo; la original se conserva en `main`.

## Pruebas

Con Mono disponible: `bash streamerbot/boinacoin/rehearsal/prueba-local.sh`. Ejecuta casos de lógica C# y de un adaptador simulado, no comprueba el panel real de Streamer.bot. El script de pruebas no necesita acceso a Kick. En la publicación inicial se comprobó la estructura sintáctica de los archivos C#, las salidas prohibidas y los saludos mediante los casos de simulación previos. La compilación de C# y la prueba en la instalación real quedan pendientes donde no haya compilador/runtime.
