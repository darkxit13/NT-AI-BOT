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
    public void DecisionHistory_KeepsOnlyConfiguredCapacity()
    {
        var history = new DecisionHistory(capacity: 1);
        var now = DateTimeOffset.UtcNow;

        history.Add(new(now, "A", BotAction.HoldPosition, "Initial test", 0.5));
        history.Add(new(now.AddSeconds(1), "B", BotAction.Regroup, "Team regroup", 0.8));

        Assert.Single(history.Records);
        Assert.Equal("B", history.Records[0].Situation);
    }

    [Fact]
    public void DecisionHistory_RejectsConfidenceOutsideRange()
    {
        var history = new DecisionHistory();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            history.Add(new(DateTimeOffset.UtcNow, "A", BotAction.HoldPosition, "Test", 1.5)));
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

    [Fact]
    public void TeamCommunication_RecordsOwnTeamChatAndMarkers()
    {
        var communication = new TeamCommunication("CT");

        var chat = new TeamCommunicationEvent(
            DateTimeOffset.UtcNow, "player-1", "CT",
            CommunicationEventType.ChatMessage, "Estou pronto.");

        var marker = new TeamCommunicationEvent(
            DateTimeOffset.UtcNow, "player-2", "ct",
            CommunicationEventType.MapMarker, "Marcador recebido.");

        Assert.True(communication.TryRecord(chat));
        Assert.True(communication.TryRecord(marker));
        Assert.Equal(2, communication.RecentEvents.Count);
    }

    [Fact]
    public void TeamCommunication_IgnoresOtherTeam()
    {
        var communication = new TeamCommunication("CT");
        var enemyMessage = new TeamCommunicationEvent(
            DateTimeOffset.UtcNow, "player-3", "TR",
            CommunicationEventType.ChatMessage, "Mensagem de outro time.");

        Assert.False(communication.TryRecord(enemyMessage));
        Assert.Empty(communication.RecentEvents);
    }

    [Fact]
    public void TeamCommunication_KeepsOnlyConfiguredCapacity()
    {
        var communication = new TeamCommunication("TR", capacity: 1);

        communication.TryRecord(new(
            DateTimeOffset.UtcNow, "player-1", "TR",
            CommunicationEventType.ChatMessage, "Primeira."));
        communication.TryRecord(new(
            DateTimeOffset.UtcNow, "player-2", "TR",
            CommunicationEventType.ChatMessage, "Segunda."));

        Assert.Single(communication.RecentEvents);
        Assert.Equal("Segunda.", communication.RecentEvents[0].Content);
    }

}
