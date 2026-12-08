namespace NT.AI.Core;

public enum BotAction
{
    HoldPosition, Regroup, Rotate, SupportTeammate, RetreatToCover, PlayObjective
}

public sealed record MatchSnapshot(
    bool HasObjectiveThreat,
    bool TeammateNeedsSupport,
    bool PositionIsCompromised,
    bool TeamIsSplit,
    bool RotationIsSafe);

/// <summary>Decide com base somente no estado recebido, sem executar ações no jogo.</summary>
public sealed class DecisionEngine
{
    public BotAction Decide(MatchSnapshot state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.HasObjectiveThreat && state.TeammateNeedsSupport)
            return BotAction.SupportTeammate;
        if (state.PositionIsCompromised)
            return BotAction.RetreatToCover;
        if (state.TeamIsSplit && state.RotationIsSafe)
            return BotAction.Regroup;
        if (state.HasObjectiveThreat)
            return BotAction.PlayObjective;
        return BotAction.HoldPosition;
    }
}
