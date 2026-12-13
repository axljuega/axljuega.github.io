"""Local-only BoinaBot rehearsal bridge behind Tailscale Serve; no public output."""
import json
import os
import re
import threading
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.request import HTTPRedirectHandler, ProxyHandler, Request, build_opener

SCENE = "/ensayo/ascensor"
CHOICES = {
    "A": "Servicio exprés. Solo bajada.",
    "B": "El botón de subir era decorativo.",
    "C": "Ascensor sin inspección técnica.",
}
ALLOWED = frozenset(x.strip().casefold() for x in
                    os.environ.get("BOINA_ALLOWED_LOGINS", "").split(",") if x.strip())
BUDGET = 1.65  # Reserva margen para la red; el cliente también impone su plazo.
LOCK = threading.Lock()


class NoRedirect(HTTPRedirectHandler):
    def redirect_request(self, *args, **kwargs):
        return None


def choose():
    start = time.monotonic()
    options = "\n".join(f"{k}: {v}" for k, v in CHOICES.items())
    body = {
        "model": "AXERA-TECH/Qwen3.5-2B",
        "stream": False,
        "max_tokens": 16,
        "temperature": 0,
        "messages": [
            {"role": "system", "content": "Eres BoinaBot. Humor seco y cómplice. "
             "Contesta solo A, B, C o PASAR si ninguna mejora el momento."},
            {"role": "user", "content": "Lauri cae al pozo, el chat dice «ascensor» "
             "y Lauri te da paso.\n" + options},
        ],
    }
    req = Request("http://127.0.0.1:8000/v1/chat/completions",
                  data=json.dumps(body).encode(), headers={"Content-Type": "application/json"})
    try:
        with build_opener(ProxyHandler({}), NoRedirect()).open(req, timeout=BUDGET) as res:
            wire = res.read(16385)
        if len(wire) > 16384:
            return 502, {"error": "invalid_model_output"}
        msg = json.loads(wire)["choices"][0]["message"]
        decision = re.sub(r"^<think>\s*</think>\s*", "",
                          (msg.get("content") or "").strip()).strip()
        if time.monotonic() - start > BUDGET:
            return 504, {"error": "model_timeout"}
        if not (msg.get("reasoning") or msg.get("reasoning_content")):
            if decision in CHOICES or decision == "PASAR":
                return 200, {"decision": decision}
        return 502, {"error": "invalid_model_output"}
    except TimeoutError:
        return 504, {"error": "model_timeout"}
    except (OSError, ValueError, TypeError, KeyError, IndexError, AttributeError):
        return 502, {"error": "model_unavailable"}


class Handler(BaseHTTPRequestHandler):
    def log_message(self, *args):
        pass  # No guardar IPs, logins, cuerpos ni datos de espectadores.

    def reply(self, status, data):
        wire = json.dumps(data).encode()
        self.send_response(status)
        self.send_header("Content-Type", "application/json")
        self.send_header("Cache-Control", "no-store")
        self.send_header("Content-Length", str(len(wire)))
        self.end_headers()
        try:
            self.wfile.write(wire)
        except (BrokenPipeError, ConnectionResetError):
            pass

    def do_POST(self):
        # Solo confiar en esta cabecera detrás de Serve y con el socket en loopback.
        logins = self.headers.get_all("Tailscale-User-Login") or []
        if len(logins) != 1 or logins[0].strip().casefold() not in ALLOWED:
            return self.reply(403, {"error": "not_allowed"})
        if self.path != SCENE:
            return self.reply(404, {"error": "unknown_scene"})
        if self.headers.get("Transfer-Encoding") or self.headers.get("Content-Length") not in (None, "0"):
            return self.reply(400, {"error": "body_not_allowed"})
        if not LOCK.acquire(blocking=False):
            return self.reply(429, {"error": "busy"})
        try:
            status, data = choose()
        finally:
            LOCK.release()
        self.reply(status, data)


if __name__ == "__main__":
    if not ALLOWED:
        raise SystemExit("Falta BOINA_ALLOWED_LOGINS. No se inicia el puente.")
    print("Ensayo BoinaBot en 127.0.0.1:8765; sin integración pública.", flush=True)
    ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
