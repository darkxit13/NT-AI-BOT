namespace NT.AI.Core;

/// <summary>Acumulador de estatísticas; integração com eventos CS2 virá depois.</summary>
public sealed class PlayerPerformance
{
    public int RoundsPlayed { get; private set; }
    public int RoundsWon { get; private set; }
    public int DamageDealt { get; private set; }
    public int TeamDamageDealt { get; private set; }
    public int RoundsSurvived { get; private set; }

    public void RecordRound(bool won, bool survived, int damageDealt, int teamDamageDealt)
    {
        if (damageDealt < 0 || teamDamageDealt < 0)
            throw new ArgumentOutOfRangeException(nameof(damageDealt));
        RoundsPlayed++;
        if (won) RoundsWon++;
        if (survived) RoundsSurvived++;
        DamageDealt += damageDealt;
        TeamDamageDealt += teamDamageDealt;
    }

    public (double WinRate, double DamageShare, double SurvivalRate) GetMetrics()
    {
        if (RoundsPlayed == 0) return (0.5, 0.5, 0.5);
        var winRate = (double)RoundsWon / RoundsPlayed;
        var survivalRate = (double)RoundsSurvived / RoundsPlayed;
        var totalDamage = DamageDealt + TeamDamageDealt;
        var damageShare = totalDamage == 0 ? 0.5 : (double)DamageDealt / totalDamage;
        return (winRate, damageShare, survivalRate);
    }
}
