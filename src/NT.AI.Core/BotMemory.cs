namespace NT.AI.Core;

/// <summary>Resultado observado de uma rodada. Não contém informação oculta do jogo.</summary>
public enum RoundOutcome
{
    Unknown,
    Won,
    Lost
}

/// <summary>Resumo de uma decisão tomada pelo bot e do resultado observado depois.</summary>
public sealed record DecisionExperience(
    string Situation,
    BotAction ChosenAction,
    RoundOutcome Outcome,
    int RoundNumber);

/// <summary>
/// Memória curta e limitada para registrar experiências recentes.
/// Serve como base para ajustar decisões; não é um modelo de machine learning.
/// </summary>
public sealed class BotMemory
{
    private readonly Queue<DecisionExperience> _recent = new();

    public BotMemory(int capacity = 100)
    {
        if (capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(capacity), "A capacidade deve ser pelo menos 1.");

        Capacity = capacity;
    }

    public int Capacity { get; }

    public IReadOnlyList<DecisionExperience> RecentExperiences => _recent.ToArray();

    public void Remember(DecisionExperience experience)
    {
        ArgumentNullException.ThrowIfNull(experience);

        if (string.IsNullOrWhiteSpace(experience.Situation))
            throw new ArgumentException("A situação precisa ser informada.", nameof(experience));

        _recent.Enqueue(experience);

        while (_recent.Count > Capacity)
            _recent.Dequeue();
    }

    /// <summary>Retorna quantas vezes uma ação apareceu em experiências com resultado conhecido.</summary>
    public int CountOutcomes(BotAction action, RoundOutcome outcome)
    {
        if (outcome == RoundOutcome.Unknown)
            return 0;

        return _recent.Count(item =>
            item.ChosenAction == action &&
            item.Outcome == outcome);
    }

    /// <summary>Calcula a taxa observada de vitória de uma ação, ou null se não houver dados.</summary>
    public double? GetObservedWinRate(BotAction action)
    {
        int wins = CountOutcomes(action, RoundOutcome.Won);
        int losses = CountOutcomes(action, RoundOutcome.Lost);
        int total = wins + losses;

        return total == 0 ? null : (double)wins / total;
    }

    public void Clear() => _recent.Clear();
}
