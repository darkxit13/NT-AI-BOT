namespace NT.AI.Core;

/// <summary>Ajusta gradualmente o desafio usando métricas da partida.</summary>
public sealed class AdaptiveDifficulty
{
    private double _level;

    public AdaptiveDifficulty(double initialLevel = 0.50)
    {
        if (double.IsNaN(initialLevel) || initialLevel < 0 || initialLevel > 1)
            throw new ArgumentOutOfRangeException(nameof(initialLevel));
        _level = initialLevel;
    }

    public double Level => _level;

    public double Update(double playerRoundWinRate, double playerDamageShare, double playerSurvivalRate)
    {
        Validate(playerRoundWinRate, nameof(playerRoundWinRate));
        Validate(playerDamageShare, nameof(playerDamageShare));
        Validate(playerSurvivalRate, nameof(playerSurvivalRate));

        var performance = playerRoundWinRate * 0.40
                        + playerDamageShare * 0.35
                        + playerSurvivalRate * 0.25;
        var target = 0.20 + performance * 0.80;
        const double adaptationRate = 0.10;

        _level += (target - _level) * adaptationRate;
        _level = Math.Clamp(_level, 0.20, 1.00);
        return _level;
    }

    private static void Validate(double value, string name)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value < 0 || value > 1)
            throw new ArgumentOutOfRangeException(name, "O valor deve estar entre 0 e 1.");
    }
}
