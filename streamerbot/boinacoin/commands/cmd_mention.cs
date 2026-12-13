// BoinaBot v4 — ensayo. Sin red, sin voz, sin mensajes públicos.
// Los controles son argumentos fijados por acciones locales, nunca por el chat.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

public class CPHInline
{
    private static readonly object Sync = new object();
    private static readonly BoinaTurno Turno = new BoinaTurno();

    private string Arg(string key)
    {
        object value;
        if (!CPH.TryGetArg<object>(key, out value) || value == null) return "";
        return value.ToString();
    }

    public bool Execute()
    {
        var control = Arg("boina_control");
        var message = Arg("message");
        long now = (long)(Stopwatch.GetTimestamp() * (1000.0 / Stopwatch.Frequency));
        BoinaTurno.Resultado resultado;
        lock (Sync)
        {
            if (control.Length > 0)
            {
                if (message.Length > 0) return false;
                resultado = Turno.Control(control, now);
            }
            else
            {
                string user = Arg("userName");
                if (String.IsNullOrWhiteSpace(user) ||
                    CPH.UserInGroup(user, Platform.Kick, "Chat Bots")) return false;
                resultado = Turno.Chat(Arg("userId"), user, message, now);
            }
        }
        // Solo textos del repertorio fijo; no usuario, mensaje original ni datos privados.
        CPH.LogInfo("[BoinaBot ensayo] " + resultado.Estado + " | " +
                    resultado.Motivo + (resultado.Texto.Length == 0 ? "" : " | " + resultado.Texto));
        return false; // No encadenar ninguna salida antigua.
    }
}

public sealed class BoinaTurno
{
    private const long VentanaMs = 8000;
    private const int MaxBienvenidas = 2048;
    private const string Bienvenida = "Buenas. Hay sitio en la esquina. La silla cojea, pero es nuestra.";
    private static readonly HashSet<string> Saludos = new HashSet<string>(StringComparer.Ordinal)
    { "hola", "buenas", "buenos dias", "buenas tardes", "buenas noches" };
    private readonly HashSet<string> saludados = new HashSet<string>(StringComparer.Ordinal);
    private string pendiente;
    private long desde;

    public sealed class Resultado
    {
        public readonly string Estado, Motivo, Texto;
        public Resultado(string estado, string motivo, string texto = "")
        {
            Estado = estado; Motivo = motivo; Texto = texto;
        }
    }

    private static Resultado Pasar(string motivo) { return new Resultado("PASAR", motivo); }

    private static string Canon(string mensaje)
    {
        var texto = new StringBuilder(mensaje.Length);
        foreach (var c in mensaje.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                texto.Append(Char.ToLowerInvariant(c));
        }
        string s = Regex.Replace(texto.ToString(), @"^[\s¿¡!?.,;:]+|[\s¿¡!?.,;:]+$", "");
        s = Regex.Replace(s, @"^@?boinabot(?:$|[\s,.:;!?¿¡]+)", "");
        s = Regex.Replace(s, @"(?:^|[\s,.:;!?¿¡]+)@?boinabot$", "");
        return Regex.Replace(s.Trim(), @"\s+", " ");
    }

    private bool Vigente(long now)
    {
        return pendiente != null && now >= desde && now - desde < VentanaMs;
    }

    public Resultado Chat(string id, string usuario, string mensaje, long now)
    {
        if (String.IsNullOrWhiteSpace(id) || id.Length > 128 ||
            String.IsNullOrWhiteSpace(mensaje) || mensaje.Length > 500 ||
            String.Equals(usuario, "boinabot", StringComparison.OrdinalIgnoreCase) ||
            mensaje.TrimStart().StartsWith("!", StringComparison.Ordinal))
            return Pasar("entrada_ignorada");

        string normal;
        try { normal = Canon(mensaje); }
        catch (ArgumentException) { return Pasar("texto_no_valido"); }
        if (!Saludos.Contains(normal))
            return Pasar(normal == "gracias" || normal == "muchas gracias"
                         ? "agradecimiento" : "sin_saludo_exacto");
        if (saludados.Contains(id) || saludados.Count >= MaxBienvenidas)
            return Pasar("bienvenida_no_repetible");
        if (Vigente(now))
            return Pasar("ya_hay_un_turno_pendiente");

        pendiente = id;
        desde = now;
        return new Resultado("ESPERAR", "falta_paso_de_la_anfitriona");
    }

    public Resultado Control(string control, long now)
    {
        if (control == "reset")
        {
            pendiente = null;
            saludados.Clear();
            return Pasar("ensayo_reiniciado");
        }
        if (control == "ahora_no" || control == "ya_respondido" || control == "cambio_tema")
        {
            pendiente = null;
            return Pasar(control);
        }
        if (control != "paso") return Pasar("control_no_reconocido");
        string id = pendiente;
        bool valido = Vigente(now);
        pendiente = null;
        if (!valido) return Pasar(id == null ? "sin_pendiente" : "caducado");
        if (saludados.Count >= MaxBienvenidas || !saludados.Add(id))
            return Pasar("bienvenida_no_repetible");
        return new Resultado("HABLAR", "ensayo_no_publicado", Bienvenida);
    }
}
