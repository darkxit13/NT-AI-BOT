namespace NT.AI.Core;

/// <summary>
/// Usa experiências anteriores para sugerir uma ação em situações já observadas.
/// Só confia no histórico quando há uma quantidade mínima de resultados conhecidos.
/// </summary>
public sealed class MemoryAdvisor
{
    private readonly BotMemory _memory;

    public MemoryAdvisor(BotMemory memory)
    {
        _memory = memory ?? throw new ArgumentNullException(nameof(memory));
    }

    public BotAction SuggestAction(
        string situation,
        IReadOnlyCollection<BotAction> candidateActions,
        BotAction fallback,
        int minimumObservations = 3)
    {
        if (string.IsNullOrWhiteSpace(situation))
            throw new ArgumentException("A situação precisa ser informada.", nameof(situation));

        ArgumentNullException.ThrowIfNull(candidateActions);

        if (minimumObservations < 1)
            throw new ArgumentOutOfRangeException(nameof(minimumObservations));

        if (candidateActions.Count == 0)
            return fallback;

        var bestAction = fallback;
        double bestScore = double.NegativeInfinity;
        bool foundReliableHistory = false;

        foreach (BotAction action in candidateActions.Distinct())
        {
            var matching = _memory.RecentExperiences
                .Where(item => string.Equals(
                    item.Situation, situation, StringComparison.OrdinalIgnoreCase))
                .Where(item => item.ChosenAction == action)
                .Where(item => item.Outcome != RoundOutcome.Unknown)
                .ToArray();

            if (matching.Length < minimumObservations)
                continue;

            int wins = matching.Count(item => item.Outcome == RoundOutcome.Won);
            int losses = matching.Length - wins;

            // Suavização simples: evita tratar poucas vitórias como certeza absoluta.
            double score = (wins + 1.0) / (wins + losses + 2.0);

            if (score > bestScore)
            {
                bestScore = score;
                bestAction = action;
                foundReliableHistory = true;
            }
        }

        return foundReliableHistory ? bestAction : fallback;
    }
}
