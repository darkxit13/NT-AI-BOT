using System.Reflection;

Console.Title = "NT AI BOT Setup";
Console.WriteLine("==================================");
Console.WriteLine("        NT AI BOT - Setup");
Console.WriteLine("==================================");
Console.WriteLine();
Console.WriteLine("Instalador independente: os arquivos do plugin estao dentro deste EXE.");
Console.WriteLine("Ele nao instala o servidor nem o CounterStrikeSharp.");
Console.WriteLine();

var assembly = Assembly.GetExecutingAssembly();
const string resourcePrefix = "NT.AI.Setup.PluginFiles/";
var resources = assembly.GetManifestResourceNames()
    .Where(name => name.StartsWith(resourcePrefix, StringComparison.Ordinal))
    .ToArray();

if (resources.Length == 0)
{
    Console.WriteLine("ERRO: este EXE nao contem os arquivos do plugin.");
    Pause();
    return 1;
}

Console.WriteLine("Informe a pasta de plugins do CounterStrikeSharp.");
Console.WriteLine(@"Exemplo: D:\CS2Server\game\csgo\addons\counterstrikesharp\plugins");
Console.Write("Pasta: ");
var destinationRoot = Console.ReadLine()?.Trim().Trim('"');

if (string.IsNullOrWhiteSpace(destinationRoot))
{
    Console.WriteLine("Nenhuma pasta informada. Instalacao cancelada.");
    Pause();
    return 1;
}

try
{
    var destination = Path.Combine(destinationRoot, "NT-AI-BOT");
    Directory.CreateDirectory(destination);

    foreach (var resourceName in resources)
    {
        var relativePath = resourceName[resourcePrefix.Length..]
            .Replace('/', Path.DirectorySeparatorChar)
            .Replace('\\', Path.DirectorySeparatorChar);
        var target = Path.Combine(destination, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);

        using var input = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Recurso nao encontrado: {resourceName}");
        using var output = File.Create(target);
        input.CopyTo(output);
    }

    Console.WriteLine();
    Console.WriteLine("Plugin instalado em:");
    Console.WriteLine(destination);
    Console.WriteLine();
    Console.WriteLine("Reinicie o servidor para testar o carregamento.");
    Console.WriteLine("Versao experimental: este plugin ainda nao controla nem substitui os bots nativos.");
    Pause();
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"Falha na instalacao: {ex.Message}");
    Pause();
    return 1;
}

static void Pause()
{
    Console.WriteLine();
    Console.Write("Pressione ENTER para fechar...");
    Console.ReadLine();
}
