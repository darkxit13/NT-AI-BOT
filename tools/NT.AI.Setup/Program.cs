using System.Diagnostics;

Console.Title = "NT AI BOT Setup";
Console.WriteLine("==================================");
Console.WriteLine("        NT AI BOT - Setup");
Console.WriteLine("==================================");
Console.WriteLine();
Console.WriteLine("Este instalador copia o plugin para a pasta escolhida.");
Console.WriteLine("Ele nao inicia o servidor nem configura o CounterStrikeSharp.");
Console.WriteLine();

var baseDirectory = AppContext.BaseDirectory;
var pluginSource = Path.Combine(baseDirectory, "plugin");

if (!Directory.Exists(pluginSource) ||
    !Directory.EnumerateFiles(pluginSource, "*.dll", SearchOption.TopDirectoryOnly).Any())
{
    Console.WriteLine("ERRO: pasta 'plugin' nao encontrada ou sem DLL.");
    Console.WriteLine("Extraia o pacote completo antes de executar Setup.exe.");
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
    Directory.CreateDirectory(destinationRoot);
    var destination = Path.Combine(destinationRoot, "NT-AI-BOT");
    Directory.CreateDirectory(destination);

    foreach (var sourceFile in Directory.EnumerateFiles(pluginSource, "*", SearchOption.AllDirectories))
    {
        var relative = Path.GetRelativePath(pluginSource, sourceFile);
        var target = Path.Combine(destination, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(sourceFile, target, overwrite: true);
    }

    Console.WriteLine();
    Console.WriteLine("Arquivos copiados para:");
    Console.WriteLine(destination);
    Console.WriteLine();
    Console.WriteLine("Reinicie o servidor para testar o carregamento do plugin.");
    Console.WriteLine("Esta versao e experimental e apenas confirma o carregamento.");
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
