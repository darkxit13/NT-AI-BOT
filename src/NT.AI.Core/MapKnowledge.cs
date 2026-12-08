namespace NT.AI.Core;

/// <summary>Região nomeada de um mapa. Coordenadas reais podem ser adicionadas pelo adaptador futuramente.</summary>
public sealed record MapRegion(
    string Map,
    string Name,
    string? Site = null,
    bool IsChokepoint = false,
    bool IsObjectiveArea = false);

/// <summary>Conexão conhecida entre duas regiões do mesmo mapa.</summary>
public sealed record MapConnection(
    string Map,
    string FromRegion,
    string ToRegion,
    double EstimatedCost = 1.0,
    bool IsNormallyTraversable = true);

/// <summary>
/// Armazena conhecimento declarado do mapa por nomes de regiões, sem depender de pixels.
/// </summary>
public sealed class MapKnowledge
{
    private readonly List<MapRegion> _regions = [];
    private readonly List<MapConnection> _connections = [];

    public IReadOnlyList<MapRegion> Regions => _regions.AsReadOnly();
    public IReadOnlyList<MapConnection> Connections => _connections.AsReadOnly();

    public void AddRegion(MapRegion region)
    {
        ArgumentNullException.ThrowIfNull(region);

        if (string.IsNullOrWhiteSpace(region.Map) || string.IsNullOrWhiteSpace(region.Name))
            throw new ArgumentException("Mapa e nome da região são obrigatórios.", nameof(region));

        bool exists = _regions.Any(item =>
            Same(item.Map, region.Map) && Same(item.Name, region.Name));

        if (!exists)
            _regions.Add(region);
    }

    public void AddConnection(MapConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        if (string.IsNullOrWhiteSpace(connection.Map) ||
            string.IsNullOrWhiteSpace(connection.FromRegion) ||
            string.IsNullOrWhiteSpace(connection.ToRegion))
            throw new ArgumentException("Mapa e regiões da conexão são obrigatórios.", nameof(connection));

        if (connection.EstimatedCost <= 0 || double.IsNaN(connection.EstimatedCost) ||
            double.IsInfinity(connection.EstimatedCost))
            throw new ArgumentOutOfRangeException(nameof(connection), "O custo deve ser um número positivo e finito.");

        bool endpointsExist =
            _regions.Any(item => Same(item.Map, connection.Map) && Same(item.Name, connection.FromRegion)) &&
            _regions.Any(item => Same(item.Map, connection.Map) && Same(item.Name, connection.ToRegion));

        if (!endpointsExist)
            throw new InvalidOperationException("Cadastre as duas regiões antes de criar a conexão.");

        bool exists = _connections.Any(item =>
            Same(item.Map, connection.Map) &&
            Same(item.FromRegion, connection.FromRegion) &&
            Same(item.ToRegion, connection.ToRegion));

        if (!exists)
            _connections.Add(connection);
    }

    public IReadOnlyList<MapConnection> GetConnectionsFrom(string map, string region)
    {
        if (string.IsNullOrWhiteSpace(map) || string.IsNullOrWhiteSpace(region))
            return [];

        return _connections
            .Where(item => Same(item.Map, map) &&
                           Same(item.FromRegion, region) &&
                           item.IsNormallyTraversable)
            .ToArray();
    }

    private static bool Same(string left, string right) =>
        string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}
