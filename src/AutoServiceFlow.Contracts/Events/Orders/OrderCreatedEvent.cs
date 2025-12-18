namespace AutoServiceFlow.Contracts.Events.Orders;

public record OrderCreatedEvent
{
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public Guid ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public string ClientEmail { get; init; } = string.Empty;
    public Guid VehicleId { get; init; }
    public string VehiclePlate { get; init; } = string.Empty;
    public string VehicleDescription { get; init; } = string.Empty;
    public List<OrderServiceItemEvent> Services { get; init; } = [];
    public List<OrderPartItemEvent> Parts { get; init; } = [];
    public decimal EstimatedTotal { get; init; }
    public DateTime CreatedAt { get; init; }
    public Guid CorrelationId { get; init; }
}

public record OrderServiceItemEvent
{
    public Guid ServiceId { get; init; }
    public string ServiceName { get; init; } = string.Empty;
    public decimal Price { get; init; }
}

public record OrderPartItemEvent
{
    public Guid PartId { get; init; }
    public string PartName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}
