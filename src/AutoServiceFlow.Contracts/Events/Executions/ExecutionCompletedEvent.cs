namespace AutoServiceFlow.Contracts.Events.Executions;

public record ExecutionCompletedEvent
{
    public Guid ExecutionId { get; init; }
    public string ExecutionCode { get; init; } = string.Empty;
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public Guid ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public Guid? TechnicianId { get; init; }
    public string? TechnicianName { get; init; }
    public string? FinalNotes { get; init; }
    public DateTime StartedAt { get; init; }
    public DateTime CompletedAt { get; init; }
    public TimeSpan Duration { get; init; }
    public Guid CorrelationId { get; init; }
}
