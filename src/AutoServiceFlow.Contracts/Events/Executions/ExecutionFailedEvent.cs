namespace AutoServiceFlow.Contracts.Events.Executions;

public record ExecutionFailedEvent
{
    public Guid ExecutionId { get; init; }
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public DateTime FailedAt { get; init; }
    public Guid CorrelationId { get; init; }
}
