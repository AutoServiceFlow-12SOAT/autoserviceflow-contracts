namespace AutoServiceFlow.Contracts.Events.Budgets;

public record BudgetRejectedEvent
{
    public Guid BudgetId { get; init; }
    public string BudgetCode { get; init; } = string.Empty;
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public Guid ClientId { get; init; }
    public string Reason { get; init; } = string.Empty;
    public DateTime RejectedAt { get; init; }
    public Guid CorrelationId { get; init; }
}
