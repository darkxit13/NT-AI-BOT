namespace NT.AI.Core;

public enum BotRole
{
    Entry,
    Support,
    Anchor,
    Scout,
    Caller
}

/// <summary>Preferências táticas de alto nível para diferenciar o comportamento dos bots.</summary>
public sealed record BotRoleProfile(
    BotRole Role,
    double Aggression,
    double Teamplay,
    double ObjectiveFocus,
    double InformationGathering);

public static class BotRoleProfiles
{
    public static BotRoleProfile Get(BotRole role) => role switch
    {
        BotRole.Entry => new(role, 0.85, 0.65, 0.75, 0.45),
        BotRole.Support => new(role, 0.55, 0.95, 0.80, 0.60),
        BotRole.Anchor => new(role, 0.40, 0.70, 0.90, 0.65),
        BotRole.Scout => new(role, 0.65, 0.70, 0.55, 0.95),
        BotRole.Caller => new(role, 0.50, 1.00, 0.90, 0.80),
        _ => throw new ArgumentOutOfRangeException(nameof(role))
    };
}
