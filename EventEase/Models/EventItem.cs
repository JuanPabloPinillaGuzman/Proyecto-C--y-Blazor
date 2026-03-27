namespace EventEase.Models;

public sealed class EventItem
{
    public int Id { get; init; }

    public required string Name { get; init; }

    public DateOnly Date { get; init; }

    public required string Location { get; init; }
}
