using System.Diagnostics;
using System.Drawing;
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows.Forms;

ApplicationConfiguration.Initialize();
Application.Run(new InstallerForm());

sealed class InstallerForm : Form
{
    private readonly TextBox pathBox = new() { ReadOnly = true, Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 24, 29), ForeColor = Color.Gainsboro, BorderStyle = BorderStyle.FixedSingle };
    private readonly Label status = new() { AutoSize = true, ForeColor = Color.Silver, Text = "Selecione a pasta raiz do servidor dedicado." };
    private readonly Button installButton = new() { Text = "INSTALAR TUDO", AutoSize = true, Enabled = false, BackColor = Color.FromArgb(190, 35, 48), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Padding = new Padding(18, 10, 18, 10) };
    private readonly ProgressBar progress = new() { Dock = DockStyle.Top, Height = 8, Style = ProgressBarStyle.Continuous };
    private static readonly HttpClient Http = CreateHttpClient();

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("NT-AI-BOT-Setup", "1.0"));
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        return client;
    }

    private static readonly Color BackgroundColor = Color.FromArgb(13, 13, 16);
    private static readonly Color PanelColor = Color.FromArgb(23, 23, 28);
    private static readonly Color AccentColor = Color.FromArgb(205, 35, 50);

    public InstallerForm()
    {
        Text = "NT AI BOT | Setup";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(900, 650);
        MaximizeBox = true;
        WindowState = FormWindowState.Maximized;
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = BackgroundColor;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 9.5f);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(24), BackColor = BackgroundColor };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        var header = new Panel { Dock = DockStyle.Fill, BackColor = BackgroundColor };
        header.Controls.Add(new Panel { BackColor = AccentColor, Location = new Point(0, 8), Size = new Size(6, 72) });
        header.Controls.Add(new Label { Text = "NT AI BOT", Font = new Font("Segoe UI", 27, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(22, 4) });
        header.Controls.Add(new Label { Text = "INSTALADOR • SERVIDOR DEDICADO CS2", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = AccentColor, AutoSize = true, Location = new Point(26, 57) });

        var panel = new Panel { Dock = DockStyle.Fill, BackColor = PanelColor, Padding = new Padding(20) };
        panel.Controls.Add(new Label { Text = "INSTALAÇÃO AUTOMÁTICA DE DEPENDÊNCIAS", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(20, 18) });
        var description = new Label
        {
            Text = "O instalador baixa as versões oficiais para Windows de Metamod:Source e CounterStrikeSharp (com runtime), configura o servidor e copia o plugin NT AI BOT.",
            ForeColor = Color.Silver, AutoSize = false, Size = new Size(820, 58), Location = new Point(20, 52),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        panel.Controls.Add(description);
        var warning = new Label
        {
            Text = "IMPORTANTE: requer um servidor dedicado CS2 já instalado e fechado durante a instalação. Não funciona na instalação comum da Steam em partidas offline e não substitui a IA nativa dos bots.",
            ForeColor = Color.FromArgb(255, 190, 95), BackColor = Color.FromArgb(48, 35, 22),
            AutoSize = false, Size = new Size(820, 76), Location = new Point(20, 122), Padding = new Padding(10),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        panel.Controls.Add(warning);
        panel.Controls.Add(new Label { Text = "PASTA RAIZ DO SERVIDOR (deve conter game\\csgo\\gameinfo.gi)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gainsboro, AutoSize = true, Location = new Point(20, 220) });
        pathBox.Location = new Point(20, 248);
        pathBox.Size = new Size(650, 40);
        pathBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        var browse = new Button { Text = "PROCURAR", Location = new Point(690, 246), Size = new Size(150, 42), BackColor = Color.FromArgb(48, 48, 56), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Top | AnchorStyles.Right };
        browse.Click += (_, _) =>
        {
            using var dialog = new FolderBrowserDialog { Description = "Selecione a pasta raiz do servidor dedicado CS2" };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                pathBox.Text = dialog.SelectedPath;
                installButton.Enabled = true;
                status.Text = "Pasta selecionada. Pronto para instalar as dependências.";
            }
        };
        panel.Controls.Add(pathBox);
        panel.Controls.Add(browse);
        panel.Resize += (_, _) =>
        {
            description.Width = Math.Max(300, panel.ClientSize.Width - 40);
            warning.Width = Math.Max(300, panel.ClientSize.Width - 40);
            browse.Left = panel.ClientSize.Width - browse.Width - 20;
            pathBox.Width = Math.Max(250, browse.Left - pathBox.Left - 20);
        };

        var actions = new Panel { Dock = DockStyle.Fill, BackColor = BackgroundColor };
        installButton.Location = new Point(0, 15);
        installButton.Height = 48;
        installButton.FlatAppearance.BorderSize = 0;
        installButton.Click += async (_, _) => await InstallAsync();
        var close = new Button { Text = "FECHAR", Location = new Point(710, 15), Size = new Size(130, 48), BackColor = Color.FromArgb(38, 38, 45), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Top | AnchorStyles.Right };
        close.Click += (_, _) => Close();
        actions.Controls.Add(installButton);
        actions.Controls.Add(close);

        var footer = new Panel { Dock = DockStyle.Fill, BackColor = BackgroundColor };
        status.Location = new Point(0, 5);
        footer.Controls.Add(status);

        root.Controls.Add(header, 0, 0);
        root.Controls.Add(panel, 0, 1);
        root.Controls.Add(actions, 0, 2);
        root.Controls.Add(footer, 0, 3);
        Controls.Add(root);
        Controls.Add(progress);
        progress.BringToFront();
    }

    private async Task InstallAsync()
    {
        installButton.Enabled = false;
        try
        {
            var serverRoot = Path.GetFullPath(pathBox.Text);
            var csgo = Path.Combine(serverRoot, "game", "csgo");
            var gameInfo = Path.Combine(csgo, "gameinfo.gi");
            if (!File.Exists(gameInfo))
                throw new InvalidOperationException("A pasta selecionada não parece ser a raiz de um servidor dedicado CS2: game\\csgo\\gameinfo.gi não foi encontrado.");

            if (Process.GetProcessesByName("cs2").Length > 0 || Process.GetProcessesByName("srcds").Length > 0)
                throw new InvalidOperationException("Feche o servidor CS2 antes de instalar ou atualizar os componentes.");

            using var confirm = new ConfirmationForm();
            if (confirm.ShowDialog(this) != DialogResult.OK) return;

            var work = Path.Combine(Path.GetTempPath(), "NT-AI-BOT-Setup");
            Directory.CreateDirectory(work);
            progress.Value = 5;
            status.Text = "Buscando versões oficiais...";

            var metamodUrl = await GetLatestMetamodWindowsUrlAsync();
            progress.Value = 15;
            status.Text = "Baixando Metamod:Source...";
            var metamodZip = Path.Combine(work, "metamod.zip");
            await DownloadAsync(metamodUrl, metamodZip);
            progress.Value = 35;

            status.Text = "Buscando CounterStrikeSharp com runtime...";
            var cssUrl = await GetLatestCounterStrikeSharpWindowsUrlAsync();
            status.Text = "Baixando CounterStrikeSharp e runtime...";
            var cssZip = Path.Combine(work, "counterstrikesharp.zip");
            await DownloadAsync(cssUrl, cssZip);
            progress.Value = 65;

            status.Text = "Instalando dependências...";
            var staging = Path.Combine(work, "extract");
            if (Directory.Exists(staging)) Directory.Delete(staging, true);
            Directory.CreateDirectory(staging);
            ExtractZipSafely(metamodZip, Path.Combine(staging, "metamod"));
            ExtractZipSafely(cssZip, Path.Combine(staging, "css"));
            CopyAddonsToCsgo(Path.Combine(staging, "metamod"), csgo);
            CopyAddonsToCsgo(Path.Combine(staging, "css"), csgo);
            EnsureMetamodSearchPath(gameInfo);
            progress.Value = 82;

            status.Text = "Copiando plugin NT AI BOT...";
            CopyEmbeddedPlugin(Path.Combine(csgo, "addons", "counterstrikesharp", "plugins", "NT-AI-BOT"));
            progress.Value = 100;
            status.Text = "Dependências e plugin instalados. Reinicie o servidor.";
            MessageBox.Show(this,
                "Instalação concluída. Foram instalados Metamod:Source, CounterStrikeSharp com runtime e os arquivos do NT AI BOT.\r\n\r\nInicie o servidor dedicado e confira a inicialização no console. O plugin atual ainda não substitui a IA nativa dos bots.\r\n\r\nNo Windows, o CounterStrikeSharp também pode exigir o Microsoft Visual C++ Redistributable x64.",
                "NT AI BOT", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            progress.Value = 0;
            status.Text = "Falha na instalação.";
            MessageBox.Show(this, ex.Message, "Erro na instalação", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            installButton.Enabled = true;
        }
    }

    private static async Task<string> GetLatestMetamodWindowsUrlAsync()
    {
        var html = await Http.GetStringAsync("https://sourcemm.net/downloads.php?branch=master&all=1");
        var match = Regex.Match(html, @"https?://[^""'\s<>]+mmsource-2\.0\.0-git\d+-windows\.zip", RegexOptions.IgnoreCase);
        if (!match.Success)
            match = Regex.Match(html, @"href=[""']([^""']*mmsource-2\.0\.0-git\d+-windows\.zip)[""']", RegexOptions.IgnoreCase);
        if (!match.Success)
            throw new InvalidOperationException("Não consegui localizar o pacote oficial atual do Metamod para Windows. Nenhuma dependência foi instalada.");
        var value = match.Groups.Count > 1 && match.Groups[1].Success ? match.Groups[1].Value : match.Value;
        return Uri.TryCreate(value, UriKind.Absolute, out var absolute) ? absolute.ToString() : new Uri(new Uri("https://sourcemm.net"), value).ToString();
    }

    private static async Task<string> GetLatestCounterStrikeSharpWindowsUrlAsync()
    {
        using var response = await Http.GetAsync("https://api.github.com/repos/roflmuffin/CounterStrikeSharp/releases/latest");
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        foreach (var asset in json.RootElement.GetProperty("assets").EnumerateArray())
        {
            var name = asset.GetProperty("name").GetString() ?? "";
            if (name.Contains("with-runtime-windows", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                return asset.GetProperty("browser_download_url").GetString()!;
        }
        throw new InvalidOperationException("A versão mais recente do CounterStrikeSharp não publicou um pacote Windows com runtime.");
    }

    private static async Task DownloadAsync(string url, string destination)
    {
        using var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        await using var input = await response.Content.ReadAsStreamAsync();
        await using var output = File.Create(destination);
        await input.CopyToAsync(output);
    }

    private static void ExtractZipSafely(string zipPath, string destination)
    {
        Directory.CreateDirectory(destination);
        var root = Path.GetFullPath(destination) + Path.DirectorySeparatorChar;
        using var archive = ZipFile.OpenRead(zipPath);
        foreach (var entry in archive.Entries)
        {
            var target = Path.GetFullPath(Path.Combine(destination, entry.FullName.Replace('/', Path.DirectorySeparatorChar)));
            if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("O pacote contém um caminho inválido.");
            if (string.IsNullOrEmpty(entry.Name)) { Directory.CreateDirectory(target); continue; }
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            entry.ExtractToFile(target, true);
        }
    }

    private static void CopyAddonsToCsgo(string extractedRoot, string csgo)
    {
        var addons = Directory.GetDirectories(extractedRoot, "addons", SearchOption.AllDirectories).FirstOrDefault();
        if (addons is null) throw new InvalidDataException("O arquivo baixado não contém a pasta addons esperada.");
        CopyDirectory(addons, Path.Combine(csgo, "addons"));
    }

    private static void CopyDirectory(string source, string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (var file in Directory.GetFiles(source))
            File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), true);
        foreach (var dir in Directory.GetDirectories(source))
            CopyDirectory(dir, Path.Combine(destination, Path.GetFileName(dir)));
    }

    private static void EnsureMetamodSearchPath(string gameInfo)
    {
        var text = File.ReadAllText(gameInfo);
        if (text.Contains("csgo/addons/metamod", StringComparison.OrdinalIgnoreCase)) return;
        var pattern = @"(Game_LowViolence\s+csgo_lv[^\r\n]*\r?\n)";
        var updated = Regex.Replace(text, pattern, "$1\t\t\tGame\t\tcsgo/addons/metamod\r\n", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(2));
        if (updated == text)
            throw new InvalidOperationException("Não encontrei a linha Game_LowViolence em gameinfo.gi. Os arquivos de dependência foram copiados, mas a configuração do Metamod não foi alterada. Faça backup e confira o arquivo manualmente.");
        File.Copy(gameInfo, gameInfo + ".nt-ai-backup", true);
        File.WriteAllText(gameInfo, updated);
    }

    private static void CopyEmbeddedPlugin(string destination)
    {
        var assembly = Assembly.GetExecutingAssembly();
        const string prefix = "NT.AI.Setup.PluginFiles/";
        var resources = assembly.GetManifestResourceNames().Where(n => n.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
        if (resources.Length == 0) throw new InvalidOperationException("Os arquivos do plugin não foram incorporados no instalador.");
        Directory.CreateDirectory(destination);
        foreach (var name in resources)
        {
            var relative = name[prefix.Length..].Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
            var target = Path.GetFullPath(Path.Combine(destination, relative));
            if (!target.StartsWith(Path.GetFullPath(destination) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Caminho inválido no pacote do plugin.");
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            using var input = assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException("Recurso ausente: " + name);
            using var output = File.Create(target);
            input.CopyTo(output);
        }
    }
}

sealed class ConfirmationForm : Form
{
    public ConfirmationForm()
    {
        Text = "Confirmar instalação";
        ClientSize = new Size(520, 190);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(23, 23, 28);
        ForeColor = Color.White;
        Controls.Add(new Label
        {
            Text = "O instalador vai baixar componentes de seus projetos oficiais, mesclar arquivos na pasta do servidor e criar um backup de gameinfo.gi. Continue somente se o servidor estiver fechado e você tiver autorização para modificá-lo.",
            Location = new Point(20, 18), Size = new Size(480, 90), ForeColor = Color.Gainsboro
        });
        var yes = new Button { Text = "CONTINUAR", DialogResult = DialogResult.OK, Location = new Point(250, 125), Size = new Size(120, 38), BackColor = Color.FromArgb(190, 35, 48), ForeColor = Color.White };
        var no = new Button { Text = "CANCELAR", DialogResult = DialogResult.Cancel, Location = new Point(380, 125), Size = new Size(120, 38), BackColor = Color.FromArgb(48, 48, 56), ForeColor = Color.White };
        Controls.Add(yes);
        Controls.Add(no);
        AcceptButton = yes;
        CancelButton = no;
    }
}
