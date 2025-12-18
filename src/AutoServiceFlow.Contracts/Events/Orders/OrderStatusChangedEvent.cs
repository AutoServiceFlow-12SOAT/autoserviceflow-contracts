namespace AutoServiceFlow.Contracts.Events.Orders;

public record OrderStatusChangedEvent
{
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public string PreviousStatus { get; init; } = string.Empty;
    public string NewStatus { get; init; } = string.Empty;
    public string? Reason { get; init; }
    public DateTime ChangedAt { get; init; }
    public Guid CorrelationId { get; init; }
}
