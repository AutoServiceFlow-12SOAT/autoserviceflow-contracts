namespace AutoServiceFlow.Contracts.Events.Budgets;

public record BudgetApprovedEvent
{
    public Guid BudgetId { get; init; }
    public string BudgetCode { get; init; } = string.Empty;
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public Guid ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public Guid VehicleId { get; init; }
    public string VehicleDescription { get; init; } = string.Empty;
    public decimal ApprovedValue { get; init; }
    public decimal TotalAmount { get; init; }
    public Guid PaymentId { get; init; }
    public string PaymentCode { get; init; } = string.Empty;
    public string PaymentMethod { get; init; } = string.Empty;
    public DateTime ApprovedAt { get; init; }
    public Guid CorrelationId { get; init; }
}
