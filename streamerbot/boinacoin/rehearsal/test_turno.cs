using System;
using System.Collections.Generic;

public enum Platform { Kick }
public class EnsayoCPH
{
    private readonly Dictionary<string, object> args;
    public readonly List<string> Logs = new List<string>();
    public EnsayoCPH(Dictionary<string, object> source) { args = source; }
    public bool TryGetArg<T>(string key, out T valor)
    {
        object item;
        if (args.TryGetValue(key, out item) && item is T)
        { valor = (T)item; return true; }
        valor = default(T); return false;
    }
    public bool UserInGroup(string usuario, Platform p, string grupo) { return usuario == "otro_bot"; }
    public void LogInfo(string s) { Logs.Add(s); }
}
public partial class CPHInline { public readonly Dictionary<string, object> args = new Dictionary<string, object>(); public readonly EnsayoCPH CPH;
    public CPHInline() { CPH = new EnsayoCPH(args); }
}
public class Pruebas
{
    private static int n;
    private static void Caso(string esperado, BoinaTurno.Resultado r)
    {
        if (r.Estado != esperado) throw new Exception("esperado " + esperado + ": " + r.Estado + " " + r.Motivo);
        if ((esperado == "HABLAR") != (r.Texto.Length > 0)) throw new Exception("Salida inesperada");
        n++;
    }
    public static void Main()
    {
        var t = new BoinaTurno();
        Caso("PASAR", t.Chat("a", "nuevo", "@BoinaBot", 0));
        Caso("ESPERAR", t.Chat("a", "nuevo", "¡Hola! @BoinaBot", 1));
        Caso("PASAR", t.Chat("b", "otro", "buenas", 2));
        Caso("HABLAR", t.Control("paso", 3));
        Caso("PASAR", t.Control("paso", 4));
        Caso("PASAR", t.Chat("a", "nuevo", "hola", 5));
        Caso("PASAR", t.Chat("c", "uno", "@BoinaBot gracias", 10));
        Caso("PASAR", t.Chat("c", "uno", "holanda", 11));
        Caso("PASAR", t.Chat("c", "uno", "Hola, ¿cómo uso el comando?", 12));
        Caso("ESPERAR", t.Chat("c", "uno", "@BoinaBot, buenos días!", 100));
        Caso("PASAR", t.Control("paso", 8100));
        Caso("ESPERAR", t.Chat("c", "uno", "buenas", 9000));
        Caso("PASAR", t.Control("ahora_no", 9001));
        Caso("PASAR", t.Control("paso", 9002));
        Caso("ESPERAR", t.Chat("c", "uno", "buenas", 9003));
        Caso("PASAR", t.Control("ya_respondido", 9004));
        Caso("PASAR", t.Control("paso", 9005));
        Caso("PASAR", t.Chat("id", "BoinaBot", "buenas", 9006));
        Caso("PASAR", t.Chat("id", "uno", "!presente", 9007));
        Caso("PASAR", t.Chat("", "uno", "hola", 9008));
        Caso("PASAR", t.Control("reset", 9009));
        Caso("ESPERAR", t.Chat("a", "nuevo", "Buenos días", 9010));
        Caso("HABLAR", t.Control("paso", 9011));

        var host = new CPHInline();
        host.args["message"] = "hola";
        host.args["userId"] = "x";
        host.args["userName"] = "otro_bot";
        if (host.Execute() || host.CPH.Logs.Count != 0) throw new Exception("Bot no filtrado");
        n++;
        host.args["userName"] = "persona";
        if (host.Execute() || !host.CPH.Logs[0].Contains("ESPERAR")) throw new Exception("Chat sin espera");
        n++;
        host.args["boina_control"] = "paso";
        if (host.Execute() || host.CPH.Logs.Count != 1) throw new Exception("Control inyectado desde chat");
        n++;
        host.args.Clear();
        host.args["boina_control"] = "paso";
        if (host.Execute() || !host.CPH.Logs[1].Contains("HABLAR")) throw new Exception("Paso sin resultado");
        n++;
        Console.WriteLine(n + " comprobaciones C# OK; sin salida pública");
    }
}
