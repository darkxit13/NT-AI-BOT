namespace NT.AI.Core;

/// <summary>Tipo de utilitária do CS2. Os dados são conhecimento de jogo, não coordenadas de pixels.</summary>
public enum UtilityType
{
    Smoke,
    Flashbang,
    HighExplosive,
    Molotov
}

/// <summary>
/// Descreve uma lineup cadastrada. StartArea e TargetArea são nomes de regiões do mapa;
/// a integração com o jogo deverá resolver posicionamento e execução depois.
/// </summary>
public sealed record UtilityLineup(
    string Map,
    string Site,
    UtilityType Type,
    string StartArea,
    string TargetArea,
    string ThrowTechnique,
    string Notes);

/// <summary>Base simples para guardar e consultar lineups cadastradas pelo projeto.</summary>
public sealed class UtilityKnowledgeBase
{
    private readonly List<UtilityLineup> _lineups = [];

    public IReadOnlyList<UtilityLineup> All => _lineups.AsReadOnly();

    public void Add(UtilityLineup lineup)
    {
        ArgumentNullException.ThrowIfNull(lineup);

        if (string.IsNullOrWhiteSpace(lineup.Map) ||
            string.IsNullOrWhiteSpace(lineup.Site) ||
            string.IsNullOrWhiteSpace(lineup.StartArea) ||
            string.IsNullOrWhiteSpace(lineup.TargetArea))
        {
            throw new ArgumentException("Mapa, bombsite, região inicial e alvo são obrigatórios.", nameof(lineup));
        }

        bool alreadyExists = _lineups.Any(item =>
            string.Equals(item.Map, lineup.Map, StringComparison.OrdinalIgnoreCase) &&
            item.Type == lineup.Type &&
            string.Equals(item.StartArea, lineup.StartArea, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(item.TargetArea, lineup.TargetArea, StringComparison.OrdinalIgnoreCase));

        if (!alreadyExists)
            _lineups.Add(lineup);
    }

    public IReadOnlyList<UtilityLineup> Find(
        string map,
        UtilityType? type = null,
        string? site = null)
    {
        if (string.IsNullOrWhiteSpace(map))
            return [];

        return _lineups
            .Where(item => string.Equals(item.Map, map, StringComparison.OrdinalIgnoreCase))
            .Where(item => type is null || item.Type == type)
            .Where(item => site is null ||
                string.Equals(item.Site, site, StringComparison.OrdinalIgnoreCase))
            .ToArray();
    }
}
