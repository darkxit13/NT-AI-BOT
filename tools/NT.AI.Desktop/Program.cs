using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

ApplicationConfiguration.Initialize();
Application.Run(new NtMainForm());

sealed class NtMainForm : Form
{
    private const int HotkeyId = 0x4E54, WmHotkey = 0x0312;
    private const uint ModNoRepeat = 0x4000, VkDelete = 0x2E;
    private readonly Label gameStatus = new() { AutoSize = true };
    private readonly Label status = new() { AutoSize = true };
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1200 };

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint key);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public NtMainForm()
    {
        Text = "NT AI BOT";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new System.Drawing.Size(800, 560);
        BackColor = Color.FromArgb(13, 13, 17);
        ForeColor = Color.White;
        Font = new System.Drawing.Font("Segoe UI", 11);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(32), RowCount = 4, ColumnCount = 1 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

        var title = new Label { Text = "NT AI BOT", Font = new System.Drawing.Font("Segoe UI", 30, System.Drawing.FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill };
        var subtitle = new Label { Text = "PROJETO DE INTELIGÊNCIA ARTIFICIAL PARA COUNTER-STRIKE 2", ForeColor = Color.FromArgb(220, 45, 58), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(23, 23, 29), Padding = new Padding(24) };
        var heading = new Label { Text = "MÓDULOS DO PROJETO", Font = new System.Drawing.Font("Segoe UI", 16, System.Drawing.FontStyle.Bold), AutoSize = true, Location = new System.Drawing.Point(24, 20) };
        var modules = new Label {
            Text = "• Núcleo de decisões e observações\r\n• Memória individual experimental\r\n• Modelo de dificuldade adaptativa\r\n• Comunicação e leitura de mensagens de equipe (integração pendente)\r\n• Conhecimento de mapas e utilitários\r\n\r\nEstado: protótipo em desenvolvimento. A integração com o Treinamento padrão da Steam ainda não está validada.",
            AutoSize = false, Dock = DockStyle.Bottom, Height = 250, ForeColor = Color.Gainsboro
        };
        panel.Controls.Add(heading); panel.Controls.Add(modules);
        gameStatus.Text = "Verificando CS2...";
        gameStatus.ForeColor = Color.Goldenrod;
        status.Text = "DEL: mostrar ou ocultar esta janela";
        status.ForeColor = Color.Silver;

        root.Controls.Add(title, 0, 0);
        root.Controls.Add(subtitle, 0, 1);
        root.Controls.Add(panel, 0, 2);
        root.Controls.Add(status, 0, 3);
        Controls.Add(root);
        Controls.Add(gameStatus);
        gameStatus.Location = new System.Drawing.Point(36, 150);

        Shown += (_, _) => {
            RegisterHotKey(Handle, HotkeyId, ModNoRepeat, VkDelete);
            timer.Tick += (_, _) => DetectGame();
            timer.Start();
            DetectGame();
        };
        FormClosed += (_, _) => { timer.Stop(); UnregisterHotKey(Handle, HotkeyId); };
    }

    private void DetectGame()
    {
        var running = Process.GetProcessesByName("cs2").Length > 0;
        gameStatus.Text = running ? "● CS2 DETECTADO" : "○ CS2 NÃO DETECTADO";
        gameStatus.ForeColor = running ? Color.LightGreen : Color.Goldenrod;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey && m.WParam.ToInt32() == HotkeyId)
        {
            if (Visible) Hide();
            else { Show(); WindowState = FormWindowState.Maximized; Activate(); }
        }
        base.WndProc(ref m);
    }
}
