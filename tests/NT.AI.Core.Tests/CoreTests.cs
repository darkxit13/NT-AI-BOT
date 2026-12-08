using NT.AI.Core;
using Xunit;

namespace NT.AI.Core.Tests;

public sealed class CoreTests
{
    [Fact]
    public void BotMemory_KeepsOnlyConfiguredCapacity()
    {
        var memory = new BotMemory(capacity: 2);

        memory.Remember(new("A", BotAction.HoldPosition, RoundOutcome.Won, 1));
        memory.Remember(new("B", BotAction.Regroup, RoundOutcome.Lost, 2));
        memory.Remember(new("C", BotAction.PlayObjective, RoundOutcome.Won, 3));

        Assert.Equal(2, memory.RecentExperiences.Count);
        Assert.Equal("B", memory.RecentExperiences[0].Situation);
    }

    [Fact]
    public void BotMemory_DoesNotCountUnknownOutcome()
    {
        var memory = new BotMemory();
        memory.Remember(new("A", BotAction.HoldPosition, RoundOutcome.Unknown, 1));

        Assert.Null(memory.GetObservedWinRate(BotAction.HoldPosition));
    }

    [Fact]
    public void MemoryAdvisor_UsesFallbackWithoutEnoughHistory()
    {
        var memory = new BotMemory();
        memory.Remember(new("A", BotAction.Regroup, RoundOutcome.Won, 1));
        var advisor = new MemoryAdvisor(memory);

        BotAction result = advisor.SuggestAction(
            "A",
            new[] { BotAction.Regroup },
            BotAction.HoldPosition,
            minimumObservations: 2);

        Assert.Equal(BotAction.HoldPosition, result);
    }

    [Fact]
    public void UtilityKnowledge_FiltersByMapTypeAndSite()
    {
        var knowledge = new UtilityKnowledgeBase();
        knowledge.Add(new(
            "de_mirage", "A", UtilityType.Smoke,
            "A Ramp", "Ticket", "Standing throw", "Verified in offline practice"));

        var found = knowledge.Find("DE_MIRAGE", UtilityType.Smoke, "a");

        Assert.Single(found);
        Assert.Equal("Ticket", found[0].TargetArea);
    }

    [Fact]
    public void UtilityPlanner_DoesNotChooseUnavailableUtility()
    {
        var knowledge = new UtilityKnowledgeBase();
        knowledge.Add(new(
            "de_mirage", "A", UtilityType.Smoke,
            "A Ramp", "Ticket", "Standing throw", "Verified"));

        var planner = new UtilityPlanner(knowledge);
        var request = new UtilityRequest(
            "de_mirage",
            "A",
            UtilityPurpose.BlockSightline,
            new HashSet<UtilityType> { UtilityType.Flashbang });

        Assert.Null(planner.ChooseUtility(request));
    }

    [Fact]
    public void MapKnowledge_RejectsConnectionToUnknownRegion()
    {
        var knowledge = new MapKnowledge();
        knowledge.AddRegion(new("de_mirage", "A Site"));

        Assert.Throws<InvalidOperationException>(() =>
            knowledge.AddConnection(new("de_mirage", "A Site", "Unknown")));
    }
}
