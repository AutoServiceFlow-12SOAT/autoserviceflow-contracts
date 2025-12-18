namespace AutoServiceFlow.Contracts.Events.Budgets;

public record BudgetGeneratedEvent
{
    public Guid BudgetId { get; init; }
    public string BudgetCode { get; init; } = string.Empty;
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public decimal TotalValue { get; init; }
    public List<BudgetItemEvent> Items { get; init; } = [];
    public DateTime CreatedAt { get; init; }
    public DateTime ExpiresAt { get; init; }
    public Guid CorrelationId { get; init; }
}

public record BudgetItemEvent
{
    public string Description { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal TotalPrice { get; init; }
}
