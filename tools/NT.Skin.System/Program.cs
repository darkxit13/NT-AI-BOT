using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Forms;
using System.Drawing;

ApplicationConfiguration.Initialize();
Application.Run(new SkinOverlay());

sealed class SkinOverlay : Form
{
    private const int HotkeyId = 0x4E54;
    private const int WmHotkey = 0x0312;
    private const uint ModNoRepeat = 0x4000;
    private const uint VkDelete = 0x2E;
    private readonly System.Windows.Forms.Timer poll = new() { Interval = 1000 };
    private readonly Label status = new();
    private readonly Label selected = new();
    private readonly FlowLayoutPanel catalog = new();
    private readonly Form indicator = new() {
        FormBorderStyle = FormBorderStyle.None,
        StartPosition = FormStartPosition.Manual,
        Location = new Point(18, 18),
        Size = new Size(250, 34),
        BackColor = Color.FromArgb(20, 110, 55),
        TopMost = true,
        ShowInTaskbar = false
    };
    private readonly Label indicatorText = new() {
        Text = "● NT SKIN SYSTEM ATIVO",
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 9, FontStyle.Bold),
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleCenter,
        Dock = DockStyle.Fill
    };
    private readonly string settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NT-AI-BOT", "skin-selection.json");
    private bool gameDetected;
    private string selectedSkin = "Nenhuma seleção";

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public SkinOverlay()
    {
        Text = "NT SKIN SYSTEM";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(620, 470);
        BackColor = Color.FromArgb(15, 15, 19);
        ForeColor = Color.White;
        TopMost = true;
        ShowInTaskbar = true;
        KeyPreview = true;

        var header = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.FromArgb(27, 27, 34) };
        header.Controls.Add(new Label { Text = "NT SKIN SYSTEM", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(20, 12) });
        status.Text = "PROCURANDO CS2...";
        status.ForeColor = Color.Goldenrod;
        status.AutoSize = true;
        status.Location = new Point(24, 52);
        header.Controls.Add(status);
        Controls.Add(header);

        selected.Text = "Seleção salva: " + selectedSkin;
        selected.ForeColor = Color.Silver;
        selected.AutoSize = true;
        selected.Location = new Point(24, 94);
        Controls.Add(selected);

        catalog.Location = new Point(20, 130);
        catalog.Size = new Size(580, 250);
        catalog.BackColor = BackColor;
        catalog.WrapContents = true;
        catalog.AutoScroll = true;
        Controls.Add(catalog);

        AddCategory("AK-47 | Redline");
        AddCategory("AWP | Asiimov");
        AddCategory("M4A1-S | Decimator");
        AddCategory("USP-S | Cortex");
        AddCategory("Faca | Doppler");
        AddCategory("Luvas | Sport");
        
        var note = new Label {
            Text = "CATÁLOGO DEMONSTRATIVO • A seleção fica salva neste PC. Este painel não altera arquivos, memória ou itens dentro do CS2.",
            ForeColor = Color.FromArgb(255, 190, 95), AutoSize = false,
            Location = new Point(24, 390), Size = new Size(560, 42)
        };
        Controls.Add(note);
        var close = new Button { Text = "FECHAR PAINEL  (DEL)", Location = new Point(400, 435), Size = new Size(184, 28), BackColor = Color.FromArgb(180, 35, 48), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        close.Click += (_, _) => Hide();
        Controls.Add(close);

        indicator.Controls.Add(indicatorText);
        LoadSelection();
        Shown += (_, _) => {
            if (!RegisterHotKey(Handle, HotkeyId, ModNoRepeat, VkDelete))
                status.Text = "DEL indisponível — outro programa está usando o atalho.";
            poll.Tick += (_, _) => CheckGame();
            poll.Start();
            CheckGame();
            Hide();
        };
        FormClosed += (_, _) => { poll.Stop(); UnregisterHotKey(Handle, HotkeyId); indicator.Close(); };
    }

    private void AddCategory(string name)
    {
        var button = new Button {
            Text = name + Environment.NewLine + "SELECIONAR",
            Size = new Size(178, 66),
            Margin = new Padding(5),
            BackColor = Color.FromArgb(35, 35, 44),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(185, 35, 50);
        button.Click += (_, _) => {
            selectedSkin = name;
            selected.Text = "Seleção salva: " + selectedSkin;
            SaveSelection();
        };
        catalog.Controls.Add(button);
    }

    private void CheckGame()
    {
        gameDetected = Process.GetProcessesByName("cs2").Length > 0;
        status.Text = gameDetected ? "● CS2 DETECTADO — NT SKIN SYSTEM ATIVO" : "○ AGUARDANDO O CS2";
        status.ForeColor = gameDetected ? Color.LightGreen : Color.Goldenrod;
        if (gameDetected) {
            if (!indicator.Visible) indicator.Show();
        } else if (indicator.Visible) {
            indicator.Hide();
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey && m.WParam.ToInt32() == HotkeyId && gameDetected)
        {
            if (Visible) Hide();
            else { Show(); Activate(); }
        }
        base.WndProc(ref m);
    }

    private void LoadSelection()
    {
        try {
            if (File.Exists(settingsPath)) {
                var data = JsonSerializer.Deserialize<SelectionData>(File.ReadAllText(settingsPath));
                if (!string.IsNullOrWhiteSpace(data?.Selected)) selectedSkin = data.Selected;
            }
        } catch { }
        selected.Text = "Seleção salva: " + selectedSkin;
    }

    private void SaveSelection()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);
        File.WriteAllText(settingsPath, JsonSerializer.Serialize(new SelectionData(selectedSkin)));
    }

    private sealed record SelectionData(string Selected);
}
