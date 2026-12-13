# Prueba privada: Pi 5 → Streamer.bot por Tailscale

Esto ensaya **una escena ficticia**, no enchufa un bot al chat. `axllm` sigue en `127.0.0.1:8000`. El [puente](pi-bridge.py) solo escucha en `127.0.0.1:8765`, acepta un POST sin cuerpo a `/ensayo/ascensor` y devuelve un ID, `PASAR` o un error. No pasa prompts, texto del modelo, logs ni datos de Kick/Discord. No se instala como servicio.

## 1. Pi: probar primero con tu propia cuenta

Deja `axllm` corriendo en la primera pestaña. En una segunda pestaña de la Pi, descarga y revisa el script antes de ejecutarlo:

```bash
curl -fSLo /tmp/boinabot-pi-bridge.py 'https://raw.githubusercontent.com/axljuega/axljuega.github.io/4dc4f9124b29665162c9520bf0984600e73e6189/streamerbot/boinacoin/rehearsal/pi-bridge.py'
less /tmp/boinabot-pi-bridge.py
```

En esa misma pestaña, escribe al prompt tu login exacto de Tailscale, no una contraseña:

```bash
read -r -p 'Login de Tailscale autorizado para esta prueba: ' BOINA_ALLOWED_LOGINS
BOINA_ALLOWED_LOGINS="$BOINA_ALLOWED_LOGINS" python3 /tmp/boinabot-pi-bridge.py
```

En otra pestaña de la Pi:

```bash
tailscale serve status
curl -sS -X POST -w '\nHTTP %{http_code}\n' http://127.0.0.1:8765/ensayo/ascensor
```

La llamada directa debe dar **403** porque no llega a través de Serve. Si el puerto 8444 no está usado por Serve y las reglas de acceso permiten tu prueba, inicia la publicación **privada**, en primer plano:

```bash
tailscale serve --https=8444 http://127.0.0.1:8765
```

Si Tailscale pide habilitar HTTPS en la tailnet, decide desde tu cuenta antes de continuar. No usar Funnel ni cambiar reglas amplias para que funcione. [Documentación de Serve](https://tailscale.com/docs/reference/tailscale-cli/serve).

## 2. Windows: primero manual, luego cabina

Desde un ordenador autorizado conectado a Tailscale, usa la URL HTTPS que imprime Serve, con el puerto 8444:

```powershell
curl.exe --max-time 2 -sS -X POST -w '\nHTTP %{http_code}\n' 'https://NOMBRE-QUE-IMPRIME-SERVE:8444/ensayo/ascensor'
```

El resultado esperado es `{"decision":"A"}`, `B`, `C` o `PASAR`. El cliente de ensayo nunca lo envía a Kick. Una identidad no autorizada no debe llegar al puente o debe recibir 403. No uses `-k` para saltarte TLS.

Para probar desde la cuenta de Lauri, comparte **solo la Pi** y verifica primero que las reglas efectivas limiten su acceso a TCP 8444 (los permisos más amplios también pueden aplicar). Si no puedes garantizar ese alcance, para en la prueba con tu propia cuenta. Reinicia únicamente el puente, poniendo los dos logins autorizados separados por coma; acepta únicamente la identidad que Serve proporciona al backend local. [Compartir dispositivos](https://tailscale.com/docs/features/sharing) y [cabeceras de identidad de Serve](https://tailscale.com/docs/features/tailscale-serve). No pegues logins ni tokens en el repo.

Tras cinco llamadas manuales, conectar una acción **duplicada** de Streamer.bot solo al registro privado. Antes y después de la consulta comprobar turno; «Ahora no» anula incluso una respuesta válida que ya venga en camino. Error o latencia: reserva local si encaja y sigue el turno; si no, silencio. `PASAR` explícito nunca activa reserva. No transferir texto del chat ni publicar ni reproducir.

## Resultado observado · 13 de diciembre de 2026

- El 8443 ya tenía un listener; no se tocó. Serve arrancó en 8444.
- Desde un equipo autorizado: una llamada devolvió `200` y el ID `A` en **1,739 s**. Esto verifica el recorrido privado hasta la Pi.
- La tanda siguiente, cinco peticiones en serie, devolvió **5/5 `504 model_timeout`** (1,668–1,677 s de extremo a extremo). Es el plazo interno del puente (1,65 s), no una desconexión de Tailscale. No se midió cuánto habría tardado el modelo en completar esas peticiones.
- **Decisión:** no activar la Pi para respuestas de la cabina. Mantener el repertorio local y el control de turno de Lauri. No ampliar permisos ni subir el plazo del directo para convertir estos fallos en respuestas tardías. Si se sigue midiendo, hacerlo aparte, sin Streamer.bot ni salidas públicas.

## Cerrar

Detén el Serve de primer plano y el puente con Ctrl+C en sus respectivas pestañas. Si sigue registrada la ruta de ensayo en 8444, retírala con `tailscale serve --https=8444 off` y comprueba con `tailscale serve status`. No usar `reset`: podría quitar otras rutas. El servidor de la Pi queda únicamente en loopback. Si se compartió la Pi solo para esta prueba, revoca el acceso temporal al terminar.
