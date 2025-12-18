namespace AutoServiceFlow.Contracts.Events.Executions;

public record ExecutionCancelledEvent
{
    public Guid ExecutionId { get; init; }
    public string ExecutionCode { get; init; } = string.Empty;
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public DateTime CancelledAt { get; init; }
    public Guid CorrelationId { get; init; }
}

