# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [v1.0.0] - 2025-12-18

### 🚀 Features

- Biblioteca de contratos de eventos para Saga Pattern
- 12 eventos definidos para comunicação entre microsserviços
- Compatível com MassTransit + RabbitMQ

### 📡 Eventos de Orders

- `OrderCreatedEvent` - OS criada
- `OrderStatusChangedEvent` - Status alterado
- `OrderCancelledEvent` - OS cancelada

### 📡 Eventos de Budgets

- `BudgetGeneratedEvent` - Orçamento gerado
- `BudgetApprovedEvent` - Orçamento aprovado
- `BudgetRejectedEvent` - Orçamento rejeitado
- `BudgetFailedEvent` - Falha na geração

### 📡 Eventos de Payments

- `PaymentConfirmedEvent` - Pagamento confirmado
- `PaymentFailedEvent` - Pagamento falhou

### 📡 Eventos de Executions

- `ExecutionStartedEvent` - Execução iniciada
- `ExecutionCompletedEvent` - Execução concluída
- `ExecutionFailedEvent` - Execução falhou
- `ExecutionCancelledEvent` - Execução cancelada

### 📚 Documentation

- README.md com lista completa de eventos
- Diagrama de fluxo de eventos

---

[v1.0.0]: https://github.com/AutoServiceFlow-12SOAT/autoserviceflow-contracts/releases/tag/v1.0.0

