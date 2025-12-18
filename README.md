# 📦 AutoServiceFlow - Contracts

> **Contratos de Eventos para Comunicação entre Microsserviços**  
> Tech Challenge FIAP - Fase 4

## 📋 Descrição

Biblioteca compartilhada contendo os contratos de eventos utilizados na comunicação assíncrona entre os microsserviços do AutoServiceFlow via **Saga Coreografada**.

## 🏗️ Arquitetura

```
┌─────────────────┐     ┌─────────────────┐     ┌─────────────────┐
│   OS Service    │     │ Billing Service │     │Execution Service│
└────────┬────────┘     └────────┬────────┘     └────────┬────────┘
         │                       │                       │
         │    ┌──────────────────┴───────────────────┐   │
         │    │                                      │   │
         └────┼──────► AutoServiceFlow.Contracts ◄───┼───┘
              │         (Eventos Compartilhados)     │
              └──────────────────────────────────────┘
                                 │
                                 ▼
                    ┌────────────────────────┐
                    │ RabbitMQ (MassTransit) │
                    └────────────────────────┘
```

## 📁 Estrutura

```
autoserviceflow-contracts/
├── src/
│   └── AutoServiceFlow.Contracts/
│       ├── Events/
│       │   ├── Orders/
│       │   │   ├── OrderCreatedEvent.cs
│       │   │   ├── OrderStatusChangedEvent.cs
│       │   │   └── OrderCancelledEvent.cs
│       │   ├── Budgets/
│       │   │   ├── BudgetGeneratedEvent.cs
│       │   │   ├── BudgetApprovedEvent.cs
│       │   │   └── BudgetRejectedEvent.cs
│       │   ├── Payments/
│       │   │   ├── PaymentCreatedEvent.cs
│       │   │   ├── PaymentConfirmedEvent.cs
│       │   │   └── PaymentFailedEvent.cs
│       │   └── Executions/
│       │       ├── ExecutionStartedEvent.cs
│       │       ├── ExecutionCompletedEvent.cs
│       │       └── ExecutionCancelledEvent.cs
│       └── AutoServiceFlow.Contracts.csproj
└── AutoServiceFlow.Contracts.sln
```

## 🔄 Fluxo de Eventos (Saga Coreografada)

```
┌──────────────┐
│ OS Service   │
│              │
│ OrderCreated ├──────────────────────────────────────────────────────┐
└──────────────┘                                                      │
                                                                      ▼
                                                          ┌───────────────────┐
                                                          │  Billing Service  │
                                                          │                   │
                                                          │ BudgetGenerated   │
                                                          └─────────┬─────────┘
                                                                    │
       ┌────────────────────────────────────────────────────────────┘
       ▼
┌──────────────┐                                          ┌───────────────────┐
│ OS Service   │◄─────── (Status: AwaitingApproval) ──────│                   │
│              │                                          │  Billing Service  │
│              │                                          │                   │
└──────────────┘                                          │ BudgetApproved    │
                                                          └─────────┬─────────┘
                                                                    │
       ┌────────────────────────────────────────────────────────────┘
       ▼
┌──────────────────┐                                      ┌───────────────────┐
│Execution Service │◄──── (Adiciona à fila) ──────────────│                   │
│                  │                                      │  Billing Service  │
│ ExecutionStarted │                                      │                   │
└────────┬─────────┘                                      │ PaymentConfirmed  │
         │                                                └───────────────────┘
         │
         ▼
┌──────────────────┐
│Execution Service │
│                  │
│ExecutionCompleted├──────────────────────────────────────┐
└──────────────────┘                                      │
                                                          ▼
                                                  ┌──────────────┐
                                                  │ OS Service   │
                                                  │              │
                                                  │ Status:      │
                                                  │ Finalized    │
                                                  └──────────────┘
```

## 📡 Eventos

| Evento | Publicado Por | Consumido Por |
|--------|---------------|---------------|
| `OrderCreatedEvent` | OS Service | Billing Service |
| `OrderStatusChangedEvent` | OS Service | Billing, Execution |
| `OrderCancelledEvent` | OS Service | Billing, Execution |
| `BudgetGeneratedEvent` | Billing Service | OS Service |
| `BudgetApprovedEvent` | Billing Service | OS, Execution |
| `BudgetRejectedEvent` | Billing Service | OS Service |
| `PaymentCreatedEvent` | Billing Service | OS Service |
| `PaymentConfirmedEvent` | Billing Service | OS, Execution |
| `PaymentFailedEvent` | Billing Service | OS Service |
| `ExecutionStartedEvent` | Execution Service | OS Service |
| `ExecutionCompletedEvent` | Execution Service | OS, Billing |
| `ExecutionCancelledEvent` | Execution Service | OS, Billing |

## 🚀 Como Usar

### Adicionar Referência

```bash
dotnet add reference ../autoserviceflow-contracts/src/AutoServiceFlow.Contracts/AutoServiceFlow.Contracts.csproj
```

### Publicar Evento

```csharp
await _publishEndpoint.Publish(new OrderCreatedEvent
{
    OrderId = order.Id,
    OrderCode = order.Code,
    ClientName = order.Client.Name,
    CreatedAt = DateTime.UtcNow,
    CorrelationId = Guid.NewGuid()
});
```

### Consumir Evento

```csharp
public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
{
    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var @event = context.Message;
        // Processar evento...
    }
}
```

## 🔧 Build

```bash
dotnet build
dotnet pack -o ./nupkg
```

---

**Tech Challenge FIAP - Fase 4**

