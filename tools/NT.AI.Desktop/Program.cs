using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Forms;

ApplicationConfiguration.Initialize();
Application.Run(new NtMainForm());

sealed class NtMainForm : Form
{
    private const int HotkeyId = 0x4E54, WmHotkey = 0x0312;
    private const uint ModNoRepeat = 0x4000, VkDelete = 0x2E;
    private const string CatalogUrl = "https://raw.githubusercontent.com/darkxit13/NT-AI-BOT/main/data/skins/catalog.json";
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };
    private readonly string dataRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NT-AI-BOT");
    private readonly string settingsFile;
    private readonly string backupRoot;
    private readonly System.Windows.Forms.Timer gameTimer = new() { Interval = 1200 };
    private readonly Label gameStatus = new() { AutoSize = true, ForeColor = Color.Goldenrod };
    private readonly Label selectionStatus = new() { AutoSize = true, ForeColor = Color.Silver };
    private readonly Label catalogStatus = new() { AutoSize = true, ForeColor = Color.Gray };
    private readonly TextBox search = new() { PlaceholderText = "Pesquisar skin, arma ou acabamento...", Width = 330 };
    private readonly ComboBox category = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
    private readonly CheckBox favoritesOnly = new() { Text = "Somente favoritos", AutoSize = true, ForeColor = Color.Gainsboro };
    private readonly ListView list = new() { View = View.Details, FullRowSelect = true, GridLines = true, MultiSelect = false, Dock = DockStyle.Fill, BackColor = Color.FromArgb(24,24,30), ForeColor = Color.White };
    private readonly Button choose = MakeButton("SALVAR SELEÇÃO");
    private readonly Button favorite = MakeButton("☆ FAVORITAR");
    private readonly Button backup = MakeButton("FAZER BACKUP");
    private readonly Button restore = MakeButton("RESTAURAR BACKUP");
    private readonly Button refresh = MakeButton("ATUALIZAR CATÁLOGO");
    private List<SkinItem> skins = new();
    private readonly HashSet<string> favorites = new(StringComparer.OrdinalIgnoreCase);
    private string? selectedId;
    private bool gameDetected;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint key);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public NtMainForm()
    {
        settingsFile = Path.Combine(dataRoot, "skin-settings.json");
        backupRoot = Path.Combine(dataRoot, "SkinBackups");
        Directory.CreateDirectory(dataRoot);
        Text = "NT AI BOT | Central";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new System.Drawing.Size(960, 650);
        BackColor = Color.FromArgb(13,13,17);
        ForeColor = Color.White;
        Font = new System.Drawing.Font("Segoe UI", 10);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1, RowCount = 5 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));

        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(22,22,28) };
        header.Controls.Add(new Label { Text = "NT AI BOT", Font = new System.Drawing.Font("Segoe UI", 27, System.Drawing.FontStyle.Bold), AutoSize = true, Location = new System.Drawing.Point(18, 6), ForeColor = Color.White });
        header.Controls.Add(new Label { Text = "CENTRAL • SKIN CATALOG • BACKUP • CS2 COMPANION", AutoSize = true, Location = new System.Drawing.Point(22, 57), ForeColor = Color.FromArgb(220,45,58) });
        gameStatus.Location = new System.Drawing.Point(600, 24);
        header.Controls.Add(gameStatus);

        var filters = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0,8,0,0) };
        category.Items.AddRange(new object[] { "Todas", "Armas", "Facas", "Luvas", "Agentes" });
        category.SelectedIndex = 0;
        filters.Controls.Add(search); filters.Controls.Add(category); filters.Controls.Add(favoritesOnly);

        list.Columns.Add("Skin", 300); list.Columns.Add("Categoria", 130); list.Columns.Add("Arma/Tipo", 150); list.Columns.Add("Acabamento", 180); list.Columns.Add("Raridade", 140);
        var actionBar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, Padding = new Padding(0,12,0,0) };
        foreach (var b in new[] { choose, favorite, backup, restore, refresh }) { b.Height = 42; b.Width = 180; actionBar.Controls.Add(b); }
        var footer = new Panel { Dock = DockStyle.Fill };
        selectionStatus.Location = new System.Drawing.Point(0, 4);
        catalogStatus.Location = new System.Drawing.Point(0, 31);
        footer.Controls.Add(selectionStatus); footer.Controls.Add(catalogStatus);

        root.Controls.Add(header,0,0); root.Controls.Add(filters,0,1); root.Controls.Add(actionBar,0,2); root.Controls.Add(list,0,3); root.Controls.Add(footer,0,4);
        Controls.Add(root);

        search.TextChanged += (_,_) => RenderList();
        category.SelectedIndexChanged += (_,_) => RenderList();
        favoritesOnly.CheckedChanged += (_,_) => RenderList();
        list.SelectedIndexChanged += (_,_) => UpdateSelection();
        choose.Click += (_,_) => SaveChosenSkin();
        favorite.Click += (_,_) => ToggleFavorite();
        backup.Click += (_,_) => CreateBackup();
        restore.Click += (_,_) => RestoreBackup();
        refresh.Click += async (_,_) => await LoadRemoteCatalog();
        LoadSettings();
        LoadEmbeddedCatalog();
        RenderList();
        Shown += async (_,_) => {
            RegisterHotKey(Handle, HotkeyId, ModNoRepeat, VkDelete);
            gameTimer.Tick += (_,_) => DetectGame();
            gameTimer.Start();
            DetectGame();
            await LoadRemoteCatalog();
        };
        FormClosed += (_,_) => { gameTimer.Stop(); UnregisterHotKey(Handle, HotkeyId); };
    }

    private static Button MakeButton(string text) => new() {
        Text = text, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(185,32,48),
        ForeColor = Color.White, Font = new System.Drawing.Font("Segoe UI",9,System.Drawing.FontStyle.Bold),
        FlatAppearance = { BorderSize = 0 }
    };

    private void LoadEmbeddedCatalog()
    {
        try {
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("NT.AI.Desktop.catalog.json");
            if (stream is null) return;
            var data = JsonSerializer.Deserialize<CatalogData>(stream);
            if (data?.Skins is not null) skins = data.Skins;
        } catch { catalogStatus.Text = "Não foi possível abrir o catálogo local."; }
    }

    private async Task LoadRemoteCatalog()
    {
        refresh.Enabled = false;
        try {
            using var response = await Http.GetAsync(CatalogUrl);
            response.EnsureSuccessStatusCode();
            await using var stream = await response.Content.ReadAsStreamAsync();
            var data = await JsonSerializer.DeserializeAsync<CatalogData>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (data?.Skins is { Count: > 0 }) {
                skins = data.Skins;
                catalogStatus.Text = $"Catálogo atualizado pelo GitHub • {skins.Count} itens.";
                RenderList();
            }
        } catch {
            catalogStatus.Text = "Usando catálogo local; atualização do GitHub indisponível.";
        } finally { refresh.Enabled = true; }
    }

    private void RenderList()
    {
        var query = search.Text.Trim();
        var cat = category.SelectedItem?.ToString() ?? "Todas";
        list.BeginUpdate(); list.Items.Clear();
        foreach (var skin in skins.Where(s =>
            (cat == "Todas" || s.Category == cat) &&
            (!favoritesOnly.Checked || favorites.Contains(s.Id)) &&
            (query.Length == 0 || (s.Name + " " + s.Weapon + " " + s.Finish).Contains(query, StringComparison.OrdinalIgnoreCase))))
        {
            var item = new ListViewItem(skin.Name);
            item.SubItems.Add(skin.Category); item.SubItems.Add(skin.Weapon); item.SubItems.Add(skin.Finish); item.SubItems.Add(skin.Rarity);
            item.Tag = skin.Id;
            if (skin.Id == selectedId) item.BackColor = Color.FromArgb(80,35,42);
            list.Items.Add(item);
        }
        list.EndUpdate();
        selectionStatus.Text = selectedId is null ? "Seleção: nenhuma" : "Seleção salva: " + (skins.FirstOrDefault(s => s.Id == selectedId)?.Name ?? selectedId);
    }

    private void UpdateSelection()
    {
        var id = list.SelectedItems.Count == 0 ? null : list.SelectedItems[0].Tag?.ToString();
        favorite.Text = id is not null && favorites.Contains(id) ? "★ REMOVER FAVORITO" : "☆ FAVORITAR";
    }

    private string? CurrentId() => list.SelectedItems.Count == 0 ? null : list.SelectedItems[0].Tag?.ToString();

    private void SaveChosenSkin()
    {
        var id = CurrentId();
        if (id is null) { MessageBox.Show(this, "Selecione uma skin no catálogo."); return; }
        selectedId = id;
        SaveSettings();
        RenderList();
        MessageBox.Show(this, "Preferência salva no NT AI BOT. Isso ainda não aplica a skin dentro do CS2.", "NT AI BOT", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ToggleFavorite()
    {
        var id = CurrentId(); if (id is null) return;
        if (!favorites.Add(id)) favorites.Remove(id);
        SaveSettings(); RenderList(); UpdateSelection();
    }

    private void SaveSettings()
    {
        Directory.CreateDirectory(dataRoot);
        File.WriteAllText(settingsFile, JsonSerializer.Serialize(new SettingsData(selectedId, favorites.ToList()), new JsonSerializerOptions { WriteIndented = true }));
    }

    private void LoadSettings()
    {
        try {
            if (!File.Exists(settingsFile)) return;
            var data = JsonSerializer.Deserialize<SettingsData>(File.ReadAllText(settingsFile));
            selectedId = data?.SelectedId;
            if (data?.Favorites is not null) foreach (var id in data.Favorites) favorites.Add(id);
        } catch { }
    }

    private void CreateBackup()
    {
        try {
            Directory.CreateDirectory(backupRoot);
            SaveSettings();
            var path = Path.Combine(backupRoot, $"NT-Skins-{DateTime.Now:yyyyMMdd-HHmmss}.zip");
            using var archive = ZipFile.Open(path, ZipArchiveMode.Create);
            archive.CreateEntryFromFile(settingsFile, "skin-settings.json");
            MessageBox.Show(this, "Backup das seleções e favoritos criado:\n" + path);
        } catch (Exception ex) { MessageBox.Show(this, "Falha no backup: " + ex.Message); }
    }

    private void RestoreBackup()
    {
        try {
            if (!Directory.Exists(backupRoot)) { MessageBox.Show(this, "Nenhum backup encontrado."); return; }
            var latest = Directory.GetFiles(backupRoot, "NT-Skins-*.zip").OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();
            if (latest is null) { MessageBox.Show(this, "Nenhum backup encontrado."); return; }
            if (MessageBox.Show(this, "Restaurar seleções e favoritos do backup mais recente?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            using var archive = ZipFile.OpenRead(latest);
            var entry = archive.GetEntry("skin-settings.json") ?? throw new InvalidDataException("Backup sem arquivo de preferências.");
            using var reader = new StreamReader(entry.Open());
            File.WriteAllText(settingsFile, reader.ReadToEnd());
            favorites.Clear(); selectedId = null; LoadSettings(); RenderList();
            MessageBox.Show(this, "Preferências restauradas.");
        } catch (Exception ex) { MessageBox.Show(this, "Falha ao restaurar: " + ex.Message); }
    }

    private void DetectGame()
    {
        gameDetected = Process.GetProcessesByName("cs2").Length > 0;
        gameStatus.Text = gameDetected ? "● CS2 DETECTADO • DEL abre/fecha o painel" : "○ CS2 não detectado • DEL abre/fecha o painel";
        gameStatus.ForeColor = gameDetected ? Color.LightGreen : Color.Goldenrod;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey && m.WParam.ToInt32() == HotkeyId) {
            if (Visible) Hide(); else { Show(); WindowState = FormWindowState.Maximized; Activate(); }
        }
        base.WndProc(ref m);
    }

    private sealed class CatalogData { public CatalogData() { } public int SchemaVersion { get; set; } public string? CatalogName { get; set; } public List<SkinItem>? Skins { get; set; } }
    private sealed class SkinItem { public SkinItem() { } public string Id { get; set; } = ""; public string Name { get; set; } = ""; public string Category { get; set; } = ""; public string Weapon { get; set; } = ""; public string Finish { get; set; } = ""; public string Rarity { get; set; } = ""; }
    private sealed class SettingsData { public SettingsData() { } public SettingsData(string? selectedId, List<string> favorites) { SelectedId = selectedId; Favorites = favorites; } public string? SelectedId { get; set; } public List<string> Favorites { get; set; } = new(); }
}
