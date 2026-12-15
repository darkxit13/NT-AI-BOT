using System.Diagnostics;
using System.Drawing;
using System.IO.Compression;
using System.Windows.Forms;

ApplicationConfiguration.Initialize();
Application.Run(new CompanionForm());

sealed class CompanionForm : Form
{
    private readonly Label gameStatus = new() { AutoSize = true, ForeColor = Color.Silver };
    private readonly Label pathStatus = new() { AutoSize = true, ForeColor = Color.Silver };
    private readonly Button backupButton = MakeButton("FAZER BACKUP DAS CONFIGURAÇÕES");
    private readonly Button restoreButton = MakeButton("RESTAURAR CONFIGURAÇÕES");
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1500 };
    private string? configDirectory;
    private readonly string backupRoot = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NT-AI-BOT", "SteamConfigBackups");

    public CompanionForm()
    {
        Text = "NT AI BOT | Steam Companion";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 520);
        Size = new Size(900, 620);
        BackColor = Color.FromArgb(13, 13, 16);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(34), RowCount = 5, ColumnCount = 1, BackColor = BackColor };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));

        var heading = new Label { Text = "NT AI BOT", Font = new Font("Segoe UI", 28, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill };
        var subtitle = new Label { Text = "COMPANION • CS2 PADRÃO DA STEAM", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(210, 45, 58), Dock = DockStyle.Fill };
        var statusPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 24, 29), Padding = new Padding(16) };
        gameStatus.Text = "Procurando o CS2...";
        gameStatus.Location = new Point(16, 12);
        pathStatus.Text = "Aguardando detecção do jogo.";
        pathStatus.Location = new Point(16, 36);
        statusPanel.Controls.Add(gameStatus);
        statusPanel.Controls.Add(pathStatus);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 10, 0, 0) };
        backupButton.Width = 340;
        backupButton.Height = 48;
        restoreButton.Width = 340;
        restoreButton.Height = 48;
        backupButton.Click += (_, _) => CreateBackup();
        restoreButton.Click += (_, _) => RestoreLatestBackup();
        buttons.Controls.Add(backupButton);
        buttons.Controls.Add(restoreButton);

        var notice = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(255, 195, 105),
            Text = "Este companion faz backup somente da pasta cfg (configurações). Ele não substitui arquivos internos da IA, não altera executáveis do CS2 e ainda não controla os bots."
        };
        var footer = new Label { Text = "Backup local em %LOCALAPPDATA%\\NT-AI-BOT\\SteamConfigBackups", Dock = DockStyle.Fill, ForeColor = Color.Gray, AutoSize = true };

        root.Controls.Add(heading, 0, 0);
        root.Controls.Add(subtitle, 0, 1);
        root.Controls.Add(statusPanel, 0, 2);
        root.Controls.Add(buttons, 0, 3);
        root.Controls.Add(notice, 0, 4);
        Controls.Add(root);
        Controls.Add(footer);
        footer.Dock = DockStyle.Bottom;
        footer.Height = 28;

        timer.Tick += (_, _) => DetectGame();
        timer.Start();
        DetectGame();
        UpdateRestoreButton();
    }

    private static Button MakeButton(string text) => new()
    {
        Text = text, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(190, 35, 48),
        ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold),
        FlatAppearance = { BorderSize = 0 }
    };

    private void DetectGame()
    {
        configDirectory = null;
        foreach (var process in Process.GetProcessesByName("cs2"))
        {
            try
            {
                var exe = process.MainModule?.FileName;
                if (string.IsNullOrWhiteSpace(exe)) continue;
                var win64 = Path.GetDirectoryName(exe);
                var bin = win64 is null ? null : Directory.GetParent(win64)?.FullName;
                var game = bin is null ? null : Directory.GetParent(bin)?.FullName;
                if (game is null) continue;
                var candidate = Path.Combine(game, "csgo", "cfg");
                if (Directory.Exists(candidate))
                {
                    configDirectory = candidate;
                    break;
                }
            }
            catch { /* Acesso ao caminho do processo pode ser negado pelo Windows. */ }
        }

        gameStatus.Text = configDirectory is null
            ? "CS2 não detectado (ou caminho de configuração indisponível)."
            : "CS2 detectado pela Steam/Windows.";
        pathStatus.Text = configDirectory ?? "Abra o CS2 ou selecione o caminho de configuração manualmente em uma versão futura.";
        backupButton.Enabled = configDirectory is not null;
        UpdateRestoreButton();
    }

    private void CreateBackup()
    {
        if (configDirectory is null || !Directory.Exists(configDirectory)) return;
        try
        {
            Directory.CreateDirectory(backupRoot);
            var archive = Path.Combine(backupRoot, $"CS2-cfg-{DateTime.Now:yyyyMMdd-HHmmss}.zip");
            ZipFile.CreateFromDirectory(configDirectory, archive, CompressionLevel.Optimal, false);
            MessageBox.Show(this, $"Backup das configurações criado:\n{archive}", "NT AI BOT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            UpdateRestoreButton();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Não foi possível criar o backup: {ex.Message}", "NT AI BOT", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RestoreLatestBackup()
    {
        if (configDirectory is null || !Directory.Exists(configDirectory)) return;
        var latest = Directory.Exists(backupRoot)
            ? Directory.GetFiles(backupRoot, "CS2-cfg-*.zip").OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault()
            : null;
        if (latest is null) return;
        var answer = MessageBox.Show(this,
            "As configurações do backup serão copiadas para a pasta cfg atual. Arquivos que não existirem no backup não serão apagados. Continuar?",
            "Confirmar restauração", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes) return;

        var staging = Path.Combine(Path.GetTempPath(), "NT-AI-BOT-Restore-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(staging);
            ZipFile.ExtractToDirectory(latest, staging, true);
            CopyDirectory(staging, configDirectory);
            MessageBox.Show(this, "Configurações restauradas. Os arquivos que não estavam no backup foram preservados.", "NT AI BOT", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"A restauração falhou: {ex.Message}", "NT AI BOT", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (Directory.Exists(staging)) Directory.Delete(staging, true);
        }
    }

    private static void CopyDirectory(string source, string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (var file in Directory.GetFiles(source))
            File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), true);
        foreach (var directory in Directory.GetDirectories(source))
            CopyDirectory(directory, Path.Combine(destination, Path.GetFileName(directory)));
    }

    private void UpdateRestoreButton()
    {
        restoreButton.Enabled = configDirectory is not null && Directory.Exists(backupRoot) &&
            Directory.GetFiles(backupRoot, "CS2-cfg-*.zip").Length > 0;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        timer.Stop();
        timer.Dispose();
        base.OnFormClosed(e);
    }
}