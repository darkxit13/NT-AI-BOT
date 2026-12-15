using System.Reflection;

Console.Title = "NT AI BOT - Verificacao e Instalacao";
Console.WriteLine("==============================================");
Console.WriteLine("       NT AI BOT - Verificacao e Instalacao");
Console.WriteLine("==============================================");
Console.WriteLine();
Console.WriteLine("IMPORTANTE:");
Console.WriteLine("Esta versao do NT AI BOT e um plugin de servidor CounterStrikeSharp.");
Console.WriteLine("Ela NAO pode ser instalada diretamente na pasta comum do CS2 da Steam");
Console.WriteLine("nem substitui a IA nativa em partidas offline locais.");
Console.WriteLine();
Console.WriteLine("Para instalar, e necessario ter um servidor CS2 dedicado com");
Console.WriteLine("Metamod:Source e CounterStrikeSharp ja instalados.");
Console.WriteLine();

Console.Write("Cole a pasta raiz do servidor CS2 (ou pressione ENTER para sair): ");
var serverRoot = Console.ReadLine()?.Trim().Trim('"');

if (string.IsNullOrWhiteSpace(serverRoot))
{
    Console.WriteLine("Instalacao cancelada.");
    Pause();
    return 0;
}

serverRoot = Path.GetFullPath(serverRoot);
var addonsPath = Path.Combine(serverRoot, "game", "csgo", "addons");
var metamodPath = Path.Combine(addonsPath, "metamod");
var cssPath = Path.Combine(addonsPath, "counterstrikesharp");
var pluginsPath = Path.Combine(cssPath, "plugins");

if (!Directory.Exists(serverRoot) ||
    !Directory.Exists(metamodPath) ||
    !Directory.Exists(cssPath))
{
    Console.WriteLine();
    Console.WriteLine("NAO FOI POSSIVEL VALIDAR UM SERVIDOR COMPATIVEL.");
    Console.WriteLine("Nao encontrei as pastas esperadas:");
    Console.WriteLine(metamodPath);
    Console.WriteLine(cssPath);
    Console.WriteLine();
    Console.WriteLine("Nao criei pastas falsas e nenhum arquivo foi copiado.");
    Console.WriteLine("A pasta comum do CS2 instalado pela Steam nao e suficiente.");
    Console.WriteLine("Esta versao nao instala nem substitui a IA dos bots em partidas offline locais.");
    Pause();
    return 1;
}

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

try
{
    var destination = Path.Combine(pluginsPath, "NT-AI-BOT");
    Directory.CreateDirectory(destination);

    foreach (var resourceName in resources)
    {
        var relativePath = resourceName[resourcePrefix.Length..]
            .Replace('/', Path.DirectorySeparatorChar)
            .Replace('\\', Path.DirectorySeparatorChar);
        var target = Path.GetFullPath(Path.Combine(destination, relativePath));
        if (!target.StartsWith(destination + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Caminho de arquivo invalido no pacote.");

        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        using var input = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Recurso nao encontrado: {resourceName}");
        using var output = File.Create(target);
        input.CopyTo(output);
    }

    Console.WriteLine();
    Console.WriteLine("Plugin copiado para:");
    Console.WriteLine(destination);
    Console.WriteLine("Reinicie o servidor para testar o carregamento.");
    Console.WriteLine("ATENCAO: o plugin atual ainda nao substitui nem controla a IA nativa dos bots.");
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
