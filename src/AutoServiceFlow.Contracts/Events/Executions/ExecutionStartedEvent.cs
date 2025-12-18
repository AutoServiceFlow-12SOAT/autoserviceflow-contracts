namespace AutoServiceFlow.Contracts.Events.Executions;

public record ExecutionStartedEvent
{
    public Guid ExecutionId { get; init; }
    public string ExecutionCode { get; init; } = string.Empty;
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public Guid? TechnicianId { get; init; }
    public string? TechnicianName { get; init; }
    public Guid? WorkstationId { get; init; }
    public string? WorkstationName { get; init; }
    public DateTime StartedAt { get; init; }
    public Guid CorrelationId { get; init; }
}

