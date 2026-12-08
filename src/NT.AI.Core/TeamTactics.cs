namespace NT.AI.Core;

public enum TeamPlan
{
    Default,
    GroupUp,
    TradeTogether,
    SplitPressure,
    SaveEquipment,
    RetakeTogether
}

/// <summary>Resumo do estado da equipe recebido pelo adaptador do servidor.</summary>
public sealed record TeamTacticalSnapshot(
    int AlliesAlive,
    int EnemiesAlive,
    int AlliesNearby,
    bool ObjectivePlanted,
    bool RetakePossible,
    bool EquipmentAdvantage,
    bool TeamIsDisorganized);

/// <summary>
/// Escolhe uma intenção coletiva. Não movimenta jogadores nem executa comandos no CS2.
/// </summary>
public sealed class TeamTactics
{
    public TeamPlan ChoosePlan(TeamTacticalSnapshot state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.AlliesAlive < 1)
            return TeamPlan.Default;

        if (state.ObjectivePlanted && state.RetakePossible)
            return TeamPlan.RetakeTogether;

        if (state.ObjectivePlanted && !state.RetakePossible)
            return TeamPlan.SaveEquipment;

        if (state.TeamIsDisorganized || state.AlliesNearby < 2)
            return TeamPlan.GroupUp;

        if (state.AlliesAlive > state.EnemiesAlive && state.EquipmentAdvantage)
            return TeamPlan.TradeTogether;

        if (state.AlliesAlive >= 3 && state.AlliesNearby >= 2)
            return TeamPlan.SplitPressure;

        return TeamPlan.Default;
    }
}
