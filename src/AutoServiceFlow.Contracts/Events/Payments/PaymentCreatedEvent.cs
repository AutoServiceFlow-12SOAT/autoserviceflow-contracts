namespace AutoServiceFlow.Contracts.Events.Payments;

public record PaymentCreatedEvent
{
    public Guid PaymentId { get; init; }
    public string PaymentCode { get; init; } = string.Empty;
    public Guid BudgetId { get; init; }
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string PaymentMethod { get; init; } = string.Empty;
    public string? ExternalPaymentUrl { get; init; }
    public DateTime CreatedAt { get; init; }
    public Guid CorrelationId { get; init; }
}

