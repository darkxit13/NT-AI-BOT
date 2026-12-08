namespace NT.AI.Core;

public enum UtilityPurpose
{
    BlockSightline,
    DisplaceOpponent,
    ClearArea,
    SupportEntry,
    DelayAdvance
}

public sealed record UtilityRequest(
    string Map,
    string Site,
    UtilityPurpose Purpose,
    IReadOnlySet<UtilityType> AvailableUtilities);

/// <summary>
/// Seleciona uma lineup cadastrada compatível com a necessidade tática.
/// Não calcula mira, pixels ou comandos de lançamento.
/// </summary>
public sealed class UtilityPlanner
{
    private readonly UtilityKnowledgeBase _knowledge;

    public UtilityPlanner(UtilityKnowledgeBase knowledge)
    {
        _knowledge = knowledge ?? throw new ArgumentNullException(nameof(knowledge));
    }

    public UtilityLineup? ChooseUtility(UtilityRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Map) ||
            string.IsNullOrWhiteSpace(request.Site) ||
            request.AvailableUtilities is null ||
            request.AvailableUtilities.Count == 0)
        {
            return null;
        }

        UtilityType[] preferred = request.Purpose switch
        {
            UtilityPurpose.BlockSightline => [UtilityType.Smoke],
            UtilityPurpose.DisplaceOpponent => [UtilityType.Molotov, UtilityType.HighExplosive],
            UtilityPurpose.ClearArea => [UtilityType.HighExplosive, UtilityType.Molotov],
            UtilityPurpose.SupportEntry => [UtilityType.Flashbang, UtilityType.Smoke],
            UtilityPurpose.DelayAdvance => [UtilityType.Molotov, UtilityType.Smoke, UtilityType.Flashbang],
            _ => []
        };

        foreach (UtilityType type in preferred)
        {
            if (!request.AvailableUtilities.Contains(type))
                continue;

            UtilityLineup? lineup = _knowledge
                .Find(request.Map, type, request.Site)
                .FirstOrDefault();

            if (lineup is not null)
                return lineup;
        }

        return null;
    }
}
