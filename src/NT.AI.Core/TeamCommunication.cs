namespace NT.AI.Core;

/// <summary>
/// Represents a communication event that the game adapter has already observed.
/// This model does not read the game or access hidden player information.
/// </summary>
public sealed record TeamCommunicationEvent(
    DateTimeOffset Timestamp,
    string SenderId,
    string SenderTeam,
    CommunicationEventType Type,
    string Content);

public enum CommunicationEventType
{
    ChatMessage,
    MapMarker
}

/// <summary>
/// Keeps only communication events from the bot's own team.
/// The server adapter is responsible for supplying events the player is allowed to see.
/// </summary>
public sealed class TeamCommunication
{
    private readonly string _ownTeam;
    private readonly int _capacity;
    private readonly Queue<TeamCommunicationEvent> _events = new();

    public TeamCommunication(string ownTeam, int capacity = 100)
    {
        if (string.IsNullOrWhiteSpace(ownTeam))
            throw new ArgumentException("Own team is required.", nameof(ownTeam));
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        _ownTeam = ownTeam.Trim();
        _capacity = capacity;
    }

    public IReadOnlyList<TeamCommunicationEvent> RecentEvents => _events.ToArray();

    public bool TryRecord(TeamCommunicationEvent communicationEvent)
    {
        ArgumentNullException.ThrowIfNull(communicationEvent);

        if (string.IsNullOrWhiteSpace(communicationEvent.SenderId) ||
            string.IsNullOrWhiteSpace(communicationEvent.Content))
            return false;

        if (!string.Equals(
                communicationEvent.SenderTeam?.Trim(),
                _ownTeam,
                StringComparison.OrdinalIgnoreCase))
            return false;

        _events.Enqueue(communicationEvent);
        while (_events.Count > _capacity)
            _events.Dequeue();

        return true;
    }
}
