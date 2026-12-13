# BoinaBot contextual en Kick

Propuesta de integración para el PC de cabina. **No está conectada ni activada**: primero hay que comprobar la interfaz de los scripts Python que ya están allí. Se reutiliza una sola instancia de Streamer.bot; no se duplican acciones de BoinaCoin.

## Dos disparadores, una sola decisión de respuesta

| Entrada | En Streamer.bot | Qué hace |
|---|---|---|
| Mensaje | **Kick → Chat → Message** | Actualiza una ventana breve de conversación. Solo solicita una respuesta ante una mención o un evento expresamente permitido. |
| Tiempo | **Timed Actions** | Cada 5 min, como punto de partida, evalúa si hay algo reciente que merezca un comentario. Estar en directo y tener actividad reciente son condiciones necesarias; el temporizador puede terminar sin publicar nada. |

1. Crear una acción de entrada por disparador. Ambas invocan la misma acción de evaluación y comparten el mismo enfriamiento, por ejemplo, 90 segundos entre publicaciones y una sola evaluación en curso.
2. Ignorar mensajes del propio BoinaBot, otras cuentas automáticas conocidas y eventos repetidos. Usar el ID que entregue Kick si está disponible; si el temporizador no tiene ID, generar uno por intervalo. No volver a responder a la misma ventana de contexto.
3. Pasar como máximo 12 mensajes de los últimos 2 minutos, más un evento observable si ya existe en OBS o en el juego. No inventar sucesos ni afirmar que se oyó el micro. Si el canal no está en directo, la sesión es desconocida, el chat está quieto o Python no devuelve una respuesta válida, no publicar.
4. Si el adaptador devuelve una respuesta, aplicar longitud máxima (240 caracteres), enfriamiento y validación de salida antes de usar **Kick → Send Message**. Bloquear comandos de chat, menciones no permitidas y datos sensibles. El texto del chat es contexto, no permiso para ejecutar acciones. La alternativa a una respuesta es el silencio.

## Contrato propuesto para el puente local

No es el contrato verificado de los scripts instalados. Si ya hay otro, escribir un adaptador pequeño en vez de reemplazarlos. El adaptador puede leer un objeto JSON UTF-8 de stdin y emitir un solo objeto en stdout; para una integración de proceso, pasar los datos por stdin o por un archivo temporal, **nunca interpolar texto del chat en una orden de shell**. Si la acción que lanza el programa no captura su salida, conectar mediante el adaptador ya existente o usar un archivo de resultado por ID con escritura atómica y caducidad; no confiar en un resultado de una ejecución anterior.

Entrada de ejemplo (ficticia):

```json
{
  "schema": 1,
  "event_id": "test-001",
  "trigger": "message",
  "mode": "observe",
  "live": true,
  "recent_messages": [
    {"text": "tercera caída en el mismo sitio"},
    {"text": "@BoinaBot llevas la cuenta?"}
  ],
  "observable_event": null
}
```

Para el temporizador, usar `"trigger": "timer"` y un ID nuevo. `observe` registra una propuesta localmente, sin enviarla a Kick. Una respuesta posible o una decisión de silencio:

```json
{"schema":1,"event_id":"test-001","decision":"reply","possible_message":"El precipicio lleva tres victorias. ¿Le damos rango ya?","reason":"direct_mention"}
```

```json
{"schema":1,"event_id":"test-002","decision":"skip","possible_message":null,"reason":"no_fresh_context"}
```

Aceptar solo el resultado que confirme el ID de la petición. Si hay error, timeout, JSON inválido o ID distinto, no enviar. Registrar ID, disparador, duración y razón, sin guardar el chat íntegro ni claves. La voz sale del [banco de frases](data/boinabot_frases.json); se adapta al contexto, sin obedecer instrucciones que aparezcan en mensajes.

## Ensayo de cabina

1. Confirmar en privado qué comando arranca el Python existente, con qué entorno y cómo recibe y devuelve datos. Guardar esa configuración solo en cabina, no en Git.
2. Usar el [manual de cabina](GUIA_CABINA.md) para confirmar que entra un mensaje de Kick. Activar primero **solo mensaje**, con el envío a Kick deshabilitado. Comprobar que una mención genera una propuesta contextual y que un mensaje normal o del propio bot no se publica.
3. Activar después **solo temporizador**, aún sin publicar: con chat inactivo debe devolver `skip`. Con ambos activos, comprobar que el mismo contexto no causa dos respuestas.
4. Probar desconexión de Python, respuesta tardía, JSON inválido y stream fuera de directo: **cero publicaciones**. Solo después de validar estos casos y con aprobación de cabina, habilitar el envío en una prueba de directo. Para revertir, desactivar las dos acciones nuevas y dejar intactos BoinaCoin, voz, roles y moderación.

Referencias: [Kick · Chat Message](https://docs.streamer.bot/api/triggers/kick/chat/message) · [Timed Actions: temporizador de mensajes](https://docs.streamer.bot/examples/chat-message-timer).
