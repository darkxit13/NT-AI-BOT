namespace NT.AI.Core;

public enum MatchPhase
{
    Warmup,
    FreezeTime,
    Live,
    RoundEnd
}

public enum ObservedTeam
{
    Unknown,
    CounterTerrorists,
    Terrorists
}

public enum ObservationConfidence
{
    DirectlyVisible,
    RecentlyHeard,
    TeammateReported,
    Unknown
}

/// <summary>
/// Representa um jogador somente quando a informação foi legitimamente observada.
/// RegionName pode ser nulo quando a posição não é conhecida.
/// </summary>
public sealed record ObservedPlayer(
    int Slot,
    ObservedTeam Team,
    bool IsAlive,
    string? RegionName,
    ObservationConfidence Confidence,
    bool IsObjectiveCarrier,
    IReadOnlySet<UtilityType> AvailableUtilities);

/// <summary>
/// Pacote de observações que um adaptador do servidor entrega ao núcleo de IA.
/// Não deve conter posições ocultas, dados de espectador ou informação privilegiada.
/// </summary>
public sealed record GameObservation(
    string MapName,
    MatchPhase Phase,
    int RoundNumber,
    ObservedTeam BotTeam,
    IReadOnlyList<ObservedPlayer> Players,
    bool ObjectivePlanted,
    string? ObjectiveRegion,
    DateTimeOffset CapturedAt);

public static class ObservationValidator
{
    public static bool IsUsable(GameObservation? observation)
    {
        if (observation is null ||
            string.IsNullOrWhiteSpace(observation.MapName) ||
            observation.RoundNumber < 0 ||
            observation.Players is null ||
            observation.CapturedAt == default)
        {
            return false;
        }

        return observation.Players.All(player =>
            player.Slot >= 0 &&
            player.AvailableUtilities is not null);
    }
}
