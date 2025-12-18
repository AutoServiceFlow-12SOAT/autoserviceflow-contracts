namespace AutoServiceFlow.Contracts.Events.Orders;

public record OrderCancelledEvent
{
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public DateTime CancelledAt { get; init; }
    public Guid CorrelationId { get; init; }
}
