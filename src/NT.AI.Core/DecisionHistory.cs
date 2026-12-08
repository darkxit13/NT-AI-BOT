namespace NT.AI.Core;

/// <summary>Registro explicável de uma decisão tomada pelo núcleo.</summary>
public sealed record DecisionRecord(
    DateTimeOffset Timestamp,
    string Situation,
    BotAction Action,
    string Reason,
    double Confidence);

/// <summary>
/// Histórico limitado para depuração e avaliação posterior.
/// Não executa ações nem altera o estado do jogo.
/// </summary>
public sealed class DecisionHistory
{
    private readonly Queue<DecisionRecord> _records = new();

    public DecisionHistory(int capacity = 250)
    {
        if (capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        Capacity = capacity;
    }

    public int Capacity { get; }

    public IReadOnlyList<DecisionRecord> Records => _records.ToArray();

    public void Add(DecisionRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        if (string.IsNullOrWhiteSpace(record.Situation))
            throw new ArgumentException("A situação é obrigatória.", nameof(record));

        if (string.IsNullOrWhiteSpace(record.Reason))
            throw new ArgumentException("O motivo da decisão é obrigatório.", nameof(record));

        if (record.Timestamp == default)
            throw new ArgumentException("O horário da decisão é obrigatório.", nameof(record));

        if (double.IsNaN(record.Confidence) ||
            double.IsInfinity(record.Confidence) ||
            record.Confidence < 0 ||
            record.Confidence > 1)
            throw new ArgumentOutOfRangeException(nameof(record), "A confiança deve ficar entre 0 e 1.");

        _records.Enqueue(record);

        while (_records.Count > Capacity)
            _records.Dequeue();
    }

    public IReadOnlyList<DecisionRecord> FindBySituation(string situation)
    {
        if (string.IsNullOrWhiteSpace(situation))
            return [];

        return _records
            .Where(record => string.Equals(
                record.Situation, situation, StringComparison.OrdinalIgnoreCase))
            .ToArray();
    }

    public void Clear() => _records.Clear();
}
