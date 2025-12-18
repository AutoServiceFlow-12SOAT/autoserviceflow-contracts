namespace AutoServiceFlow.Contracts.Events.Payments;

public record PaymentConfirmedEvent
{
    public Guid PaymentId { get; init; }
    public string PaymentCode { get; init; } = string.Empty;
    public Guid BudgetId { get; init; }
    public string BudgetCode { get; init; } = string.Empty;
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public Guid ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string PaymentMethod { get; init; } = string.Empty;
    public string? ExternalPaymentId { get; init; }
    public DateTime ConfirmedAt { get; init; }
    public DateTime PaidAt { get; init; }
    public Guid CorrelationId { get; init; }
}
