# 📦 AutoServiceFlow - Contracts

> **Contratos de Eventos para Comunicação entre Microsserviços**  
> Tech Challenge FIAP - Fase 4 | Pós-Tech Software Architecture

## 📋 Descrição

Biblioteca compartilhada contendo os **contratos de eventos** utilizados na comunicação assíncrona entre os microsserviços do AutoServiceFlow via **Saga Coreografada** com RabbitMQ e MassTransit.

## 🏗️ Arquitetura

```mermaid
graph TB
    subgraph "Microsserviços"
        OS[OS Service]
        BILL[Billing Service]
        EXEC[Execution Service]
    end
    
    subgraph "Shared Library"
        CONTRACTS[AutoServiceFlow.Contracts]
    end
    
    subgraph "Message Broker"
        RMQ[RabbitMQ + MassTransit]
    end
    
    OS --> CONTRACTS
    BILL --> CONTRACTS
    EXEC --> CONTRACTS
    
    CONTRACTS --> RMQ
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
│       │   │   ├── BudgetRejectedEvent.cs
│       │   │   └── BudgetFailedEvent.cs
│       │   ├── Payments/
│       │   │   ├── PaymentConfirmedEvent.cs
│       │   │   └── PaymentFailedEvent.cs
│       │   └── Executions/
│       │       ├── ExecutionStartedEvent.cs
│       │       ├── ExecutionCompletedEvent.cs
│       │       └── ExecutionFailedEvent.cs
│       └── AutoServiceFlow.Contracts.csproj
└── AutoServiceFlow.Contracts.sln
```

## 🔄 Fluxo Completo da Saga (Happy Path)

```mermaid
sequenceDiagram
    participant C as Cliente
    participant OS as OS Service
    participant B as Billing Service
    participant E as Execution Service
    
    rect rgb(200, 230, 200)
        Note over C,E: 1. Criação da Ordem
        C->>OS: POST /orders
        OS->>B: OrderCreatedEvent
    end
    
    rect rgb(200, 220, 240)
        Note over C,E: 2. Geração do Orçamento
        B->>OS: BudgetGeneratedEvent
        Note over OS: Status → AwaitingApproval
    end
    
    rect rgb(240, 220, 200)
        Note over C,E: 3. Aprovação do Orçamento
        C->>B: POST /budgets/{id}/approve
        B->>OS: BudgetApprovedEvent
        B->>E: BudgetApprovedEvent
        Note over OS: Status → InExecution
        Note over E: Cria Execução na Fila
    end
    
    rect rgb(220, 240, 220)
        Note over C,E: 4. Confirmação de Pagamento
        B->>OS: PaymentConfirmedEvent
        B->>E: PaymentConfirmedEvent
    end
    
    rect rgb(200, 200, 240)
        Note over C,E: 5. Conclusão da Execução
        E->>OS: ExecutionCompletedEvent
        Note over OS: Status → Finalized
    end
```

## 🔥 Fluxo de Compensação (Falhas)

```mermaid
sequenceDiagram
    participant OS as OS Service
    participant B as Billing Service
    participant E as Execution Service
    
    rect rgb(255, 200, 200)
        Note over OS,E: Cenário: Falha no Orçamento
        B->>OS: BudgetFailedEvent
        Note over OS: Compensação: Status → Received
    end
    
    rect rgb(255, 220, 200)
        Note over OS,E: Cenário: Falha no Pagamento
        B->>OS: PaymentFailedEvent
        Note over OS: Compensação: Status → AwaitingApproval
    end
    
    rect rgb(255, 240, 200)
        Note over OS,E: Cenário: Falha na Execução
        E->>OS: ExecutionFailedEvent
        Note over OS: Compensação: Status → AwaitingApproval
    end
```

## 📡 Mapa de Eventos

```mermaid
graph LR
    subgraph "OS Service"
        A[OrderCreatedEvent]
        B[OrderStatusChangedEvent]
        C[OrderCancelledEvent]
    end
    
    subgraph "Billing Service"
        D[BudgetGeneratedEvent]
        E[BudgetApprovedEvent]
        F[BudgetRejectedEvent]
        G[BudgetFailedEvent]
        H[PaymentConfirmedEvent]
        I[PaymentFailedEvent]
    end
    
    subgraph "Execution Service"
        J[ExecutionStartedEvent]
        K[ExecutionCompletedEvent]
        L[ExecutionFailedEvent]
    end
    
    A --> D
    D --> B
    E --> B
    E --> J
    F --> B
    H --> B
    K --> B
```

## 📊 Tabela de Eventos

| Evento | Publicado Por | Consumido Por | Descrição |
|--------|---------------|---------------|-----------|
| `OrderCreatedEvent` | OS Service | Billing | Nova ordem criada |
| `OrderStatusChangedEvent` | OS Service | Billing, Execution | Status alterado |
| `OrderCancelledEvent` | OS Service | Billing, Execution | Ordem cancelada |
| `BudgetGeneratedEvent` | Billing | OS | Orçamento gerado |
| `BudgetApprovedEvent` | Billing | OS, Execution | Orçamento aprovado |
| `BudgetRejectedEvent` | Billing | OS | Orçamento rejeitado |
| `BudgetFailedEvent` | Billing | OS | Falha no orçamento (compensação) |
| `PaymentConfirmedEvent` | Billing | OS, Execution | Pagamento confirmado |
| `PaymentFailedEvent` | Billing | OS | Pagamento falhou (compensação) |
| `ExecutionStartedEvent` | Execution | OS | Execução iniciada |
| `ExecutionCompletedEvent` | Execution | OS | Execução finalizada |
| `ExecutionFailedEvent` | Execution | OS | Execução falhou (compensação) |

## 🚀 Como Usar

### Adicionar Referência

```bash
dotnet add reference ../autoserviceflow-contracts/src/AutoServiceFlow.Contracts/AutoServiceFlow.Contracts.csproj
```

### Publicar Evento

```csharp
using AutoServiceFlow.Contracts.Events.Orders;

await _publishEndpoint.Publish(new OrderCreatedEvent
{
    OrderId = order.Id,
    OrderCode = order.Code.Value,
    ClientId = order.Vehicle.ClientId,
    ClientName = order.Vehicle.Client.Name.Value,
    VehicleId = order.VehicleId,
    VehicleDescription = $"{order.Vehicle.Brand} {order.Vehicle.Model}",
    CreatedAt = DateTime.UtcNow,
    CorrelationId = Guid.NewGuid()
});
```

### Consumir Evento

```csharp
using AutoServiceFlow.Contracts.Events.Orders;

public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
{
    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var @event = context.Message;
        
        // Processar evento...
        var budget = Budget.Create(
            @event.OrderId,
            @event.ClientName,
            @event.VehicleDescription,
            DateTime.UtcNow
        );
        
        await _repository.AddAsync(budget);
    }
}
```

### Registrar Consumer (MassTransit)

```csharp
services.AddMassTransit(x =>
{
    x.AddConsumer<OrderCreatedConsumer>();
    
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
        
        cfg.ReceiveEndpoint("billing-order-created", e =>
        {
            e.ConfigureConsumer<OrderCreatedConsumer>(context);
        });
    });
});
```

## 📦 Estrutura dos Eventos

### Evento Base

```csharp
public record OrderCreatedEvent
{
    public Guid OrderId { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public Guid ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public Guid VehicleId { get; init; }
    public string VehicleDescription { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public Guid CorrelationId { get; init; }
}
```

### Evento de Compensação

```csharp
public record BudgetFailedEvent
{
    public Guid OrderId { get; init; }
    public string Reason { get; init; } = string.Empty;
    public DateTime FailedAt { get; init; }
    public Guid CorrelationId { get; init; }
}
```

## 🔧 Build

```bash
dotnet build
dotnet pack -o ./nupkg
```

## 🛠️ Tecnologias

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| .NET | 9.0 | Framework |
| MassTransit | 8.x | Abstração de mensageria |
| RabbitMQ | 3.x | Message Broker |

---

**Autor:** Rafael Henrique Barbosa Pereira (RM366243)  
**Instituição:** FIAP - Pós-Tech Software Architecture  
**Fase:** 4 - Arquitetura de Microsserviços
