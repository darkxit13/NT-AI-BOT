using System.Reflection;
using System.Windows.Forms;

ApplicationConfiguration.Initialize();
Application.Run(new InstallerForm());

sealed class InstallerForm : Form
{
    private readonly TextBox pathBox = new() { ReadOnly = true, Dock = DockStyle.Fill };
    private readonly Label status = new() { AutoSize = true, Text = "Selecione a pasta raiz de um servidor CS2 dedicado." };
    private readonly Button installButton = new() { Text = "Verificar e instalar", AutoSize = true, Enabled = false };

    public InstallerForm()
    {
        Text = "NT AI BOT - Instalador";
        Width = 680;
        Height = 350;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var title = new Label { Text = "NT AI BOT", AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 20, System.Drawing.FontStyle.Bold), Dock = DockStyle.Top };
        var description = new Label
        {
            Text = "Instalador experimental do plugin CounterStrikeSharp.\r\n\r\nIMPORTANTE: esta versão exige um servidor CS2 dedicado com Metamod:Source e CounterStrikeSharp. Ela NÃO funciona na instalação comum da Steam e NÃO substitui a IA nativa dos bots em partidas offline.",
            AutoSize = true,
            MaximumSize = new System.Drawing.Size(620, 0),
            Dock = DockStyle.Top
        };
        var browse = new Button { Text = "Procurar servidor...", AutoSize = true };
        browse.Click += (_, _) =>
        {
            using var dialog = new FolderBrowserDialog { Description = "Selecione a pasta raiz do servidor CS2 dedicado" };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                pathBox.Text = dialog.SelectedPath;
                installButton.Enabled = true;
                status.Text = "Pasta selecionada. Clique em Verificar e instalar.";
            }
        };
        installButton.Click += (_, _) => Install();
        var pathPanel = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2 };
        pathPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pathPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pathPanel.Controls.Add(pathBox, 0, 0);
        pathPanel.Controls.Add(browse, 1, 0);

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 12, 0, 0) };
        bottom.Controls.Add(installButton);
        var close = new Button { Text = "Fechar", AutoSize = true };
        close.Click += (_, _) => Close();
        bottom.Controls.Add(close);

        var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(18), AutoScroll = true };
        layout.Controls.Add(title);
        layout.Controls.Add(description);
        layout.Controls.Add(new Label { Text = "Pasta do servidor:", AutoSize = true, Padding = new Padding(0, 14, 0, 4) });
        layout.Controls.Add(pathPanel);
        layout.Controls.Add(status);
        Controls.Add(layout);
        Controls.Add(bottom);
    }

    private void Install()
    {
        try
        {
            var root = Path.GetFullPath(pathBox.Text);
            var addons = Path.Combine(root, "game", "csgo", "addons");
            var metamod = Path.Combine(addons, "metamod");
            var css = Path.Combine(addons, "counterstrikesharp");
            if (!Directory.Exists(root) || !Directory.Exists(metamod) || !Directory.Exists(css))
            {
                status.Text = "Servidor compatível não encontrado. Nenhum arquivo foi alterado.";
                MessageBox.Show(this,
                    "Não encontrei as pastas Metamod e CounterStrikeSharp dentro do servidor selecionado.\r\n\r\nA instalação comum do CS2 pela Steam não é compatível com este plugin.",
                    "Servidor não compatível", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var assembly = Assembly.GetExecutingAssembly();
            const string prefix = "NT.AI.Setup.PluginFiles/";
            var resources = assembly.GetManifestResourceNames().Where(n => n.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
            if (resources.Length == 0)
            {
                MessageBox.Show(this, "Os arquivos do plugin não estão incorporados neste instalador.", "Pacote incompleto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var destination = Path.Combine(css, "plugins", "NT-AI-BOT");
            Directory.CreateDirectory(destination);
            foreach (var name in resources)
            {
                var relative = name[prefix.Length..].Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
                var target = Path.GetFullPath(Path.Combine(destination, relative));
                if (!target.StartsWith(destination + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Caminho inválido no pacote.");
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                using var input = assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException("Recurso ausente: " + name);
                using var output = File.Create(target);
                input.CopyTo(output);
            }

            status.Text = "Plugin copiado. Reinicie o servidor para testar.";
            MessageBox.Show(this,
                "Plugin copiado com sucesso para:\r\n" + destination + "\r\n\r\nAviso: o plugin atual ainda não substitui a IA nativa dos bots.",
                "Instalação concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            status.Text = "Falha na instalação.";
            MessageBox.Show(this, ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
