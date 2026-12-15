using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

ApplicationConfiguration.Initialize();
Application.Run(new InstallerForm());

sealed class InstallerForm : Form
{
    private readonly TextBox pathBox = new() { ReadOnly = true, Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 24, 29), ForeColor = Color.Gainsboro, BorderStyle = BorderStyle.FixedSingle };
    private readonly Label status = new() { AutoSize = true, ForeColor = Color.Silver, Text = "Aguardando seleção da pasta do servidor." };
    private readonly Button installButton = new() { Text = "INSTALAR PLUGIN", AutoSize = true, Enabled = false, BackColor = Color.FromArgb(190, 35, 48), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Padding = new Padding(18, 10, 18, 10) };
    private readonly ProgressBar progress = new() { Dock = DockStyle.Top, Height = 8, Style = ProgressBarStyle.Continuous, ForeColor = Color.FromArgb(210, 38, 52) };

    private static readonly Color BackgroundColor = Color.FromArgb(13, 13, 16);
    private static readonly Color PanelColor = Color.FromArgb(23, 23, 28);
    private static readonly Color AccentColor = Color.FromArgb(205, 35, 50);

    public InstallerForm()
    {
        Text = "NT AI BOT | Setup";
        ClientSize = new Size(760, 510);
        MinimumSize = new Size(760, 510);
        MaximumSize = new Size(760, 510);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = BackgroundColor;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 9.5f);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(24), BackColor = BackgroundColor };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        var header = new Panel { Dock = DockStyle.Fill, BackColor = BackgroundColor };
        var mark = new Panel { BackColor = AccentColor, Location = new Point(0, 8), Size = new Size(6, 72) };
        var title = new Label { Text = "NT AI BOT", Font = new Font("Segoe UI", 27, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(22, 4) };
        var subtitle = new Label { Text = "INSTALADOR OFICIAL • WINDOWS", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = AccentColor, AutoSize = true, Location = new Point(26, 57) };
        header.Controls.Add(mark);
        header.Controls.Add(title);
        header.Controls.Add(subtitle);

        var panel = new Panel { Dock = DockStyle.Fill, BackColor = PanelColor, Padding = new Padding(20) };
        var panelTitle = new Label { Text = "CONFIGURAÇÃO DA INSTALAÇÃO", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(20, 18) };
        var description = new Label
        {
            Text = "Selecione a pasta raiz de um servidor dedicado do Counter-Strike 2. O instalador verifica os componentes necessários antes de copiar o plugin.",
            ForeColor = Color.Silver, AutoSize = false, Size = new Size(650, 48), Location = new Point(20, 52)
        };
        var warning = new Label
        {
            Text = "ATENÇÃO  Esta versão exige Metamod:Source e CounterStrikeSharp. Não funciona na instalação comum da Steam em partidas offline e ainda não substitui a IA nativa dos bots.",
            ForeColor = Color.FromArgb(255, 190, 95), BackColor = Color.FromArgb(48, 35, 22),
            AutoSize = false, Size = new Size(650, 64), Location = new Point(20, 111), Padding = new Padding(10)
        };
        var folderLabel = new Label { Text = "PASTA DO SERVIDOR", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.Gainsboro, AutoSize = true, Location = new Point(20, 194) };
        pathBox.Location = new Point(20, 220);
        pathBox.Size = new Size(500, 32);
        var browse = new Button { Text = "PROCURAR", Location = new Point(530, 218), Size = new Size(140, 36), BackColor = Color.FromArgb(48, 48, 56), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        browse.FlatAppearance.BorderColor = Color.FromArgb(75, 75, 85);
        browse.Click += (_, _) =>
        {
            using var dialog = new FolderBrowserDialog { Description = "Selecione a pasta raiz do servidor CS2 dedicado" };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                pathBox.Text = dialog.SelectedPath;
                installButton.Enabled = true;
                status.Text = "Pasta selecionada. Pronto para verificar.";
            }
        };
        panel.Controls.Add(panelTitle);
        panel.Controls.Add(description);
        panel.Controls.Add(warning);
        panel.Controls.Add(folderLabel);
        panel.Controls.Add(pathBox);
        panel.Controls.Add(browse);

        var actions = new Panel { Dock = DockStyle.Fill, BackColor = BackgroundColor };
        installButton.Location = new Point(0, 15);
        installButton.Height = 44;
        installButton.FlatAppearance.BorderSize = 0;
        installButton.Click += (_, _) => Install();
        var close = new Button { Text = "FECHAR", Location = new Point(570, 15), Size = new Size(100, 44), BackColor = Color.FromArgb(38, 38, 45), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        close.FlatAppearance.BorderSize = 0;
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

    private void Install()
    {
        try
        {
            progress.Value = 15;
            var root = Path.GetFullPath(pathBox.Text);
            var addons = Path.Combine(root, "game", "csgo", "addons");
            var metamod = Path.Combine(addons, "metamod");
            var css = Path.Combine(addons, "counterstrikesharp");
            if (!Directory.Exists(root) || !Directory.Exists(metamod) || !Directory.Exists(css))
            {
                progress.Value = 0;
                status.Text = "Servidor compatível não encontrado. Nenhum arquivo foi alterado.";
                MessageBox.Show(this,
                    "Não encontrei Metamod e CounterStrikeSharp no servidor selecionado. A instalação comum do CS2 pela Steam não é compatível com este plugin.",
                    "Servidor não compatível", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            progress.Value = 35;
            var assembly = Assembly.GetExecutingAssembly();
            const string prefix = "NT.AI.Setup.PluginFiles/";
            var resources = assembly.GetManifestResourceNames().Where(n => n.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
            if (resources.Length == 0)
            {
                progress.Value = 0;
                MessageBox.Show(this, "Os arquivos do plugin não estão incorporados neste instalador.", "Pacote incompleto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var destination = Path.Combine(css, "plugins", "NT-AI-BOT");
            Directory.CreateDirectory(destination);
            var copied = 0;
            foreach (var name in resources)
            {
                var relative = name[prefix.Length..].Replace('/', Path.DirectorySeparatorChar).Replace('\\\\', Path.DirectorySeparatorChar);
                var target = Path.GetFullPath(Path.Combine(destination, relative));
                if (!target.StartsWith(destination + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Caminho inválido no pacote.");
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                using var input = assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException("Recurso ausente: " + name);
                using var output = File.Create(target);
                input.CopyTo(output);
                copied++;
                progress.Value = 35 + (int)(60.0 * copied / resources.Length);
            }

            progress.Value = 100;
            status.Text = "Plugin copiado. Reinicie o servidor para testar.";
            MessageBox.Show(this,
                "Arquivos copiados para:\\r\\n" + destination + "\\r\\n\\r\\nO plugin atual ainda não substitui a IA nativa dos bots.",
                "Instalação concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            progress.Value = 0;
            status.Text = "Falha na instalação.";
            MessageBox.Show(this, ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
