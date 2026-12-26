## Diagrama de clases

```mermaid

classDiagram
    class PedidoController {
        -ILogger logger
        -IMediator mediator
        +Post(CrearPedidoCommand)
    }

    class CrearPedidoCommand {
        +int clienteId
        +List~CrearPedidoItemDto~ Items
        +FormaPago formaPago
    }

    class CrearPedidoItemDto {
        +int ProductoId
        +int Cantidad
    }

    class CrearPedidoResult {
        +int PedidoId
    }

    class CrearPedidoHandler {
        -IPedidoRepository pedidoRepository
        -IDomainEventDispatcherPedidoConfirmado dispatcher
        +Handle(CrearPedidoCommand)
    }

    class IPedidoRepository {
        <<interface>>
        +AddAsync(Pedido)
    }

    class PedidoRepository {
        -ApplicationDbContext context
        +AddAsync(Pedido)
    }

    class CommonEvent {
        -List~ICommonEvents~ events
        +DomainEvents
        #AddCommonEvent(ICommonEvents)
        +ClearCommonEvents()
    }

    class ICommonEvents {
        <<interface>>
    }

    class Pedido {
        +int Id
        +int ClienteId
        +int _cantTotal
        +FormaPago FormaPago
        +bool Confirmado
        +IReadOnlyCollection~PedidoItem~ Items
        +Crear()
        +Confirmar()
        +AgregarEvento()
    }

    class PedidoItem {
        +int Id
        +int ProductoId
        +int Cantidad
        +ActualizarCantidad()
    }

    class FormaPago {
        <<Value Object>>
        +string Tipo
    }

    class EventPedidoConfirmado {
        <<Domain Event>>
        +Pedido Pedido
        +DateTimeOffset OccurredOn
    }

    class IDomainEventDispatcherPedidoConfirmado {
        <<interface>>
        +DispatchAsync(Pedido)
    }

    class DomainEventDispatcherPedidoConfirmado {
        -IPublisher publisher
        +DispatchAsync(Pedido)
    }

    class PedidoConfirmadoNotification {
        <<MediatR Notification>>
        +Pedido Pedido
    }

    class PedidoConfirmadoDescontarStockHandler {
        +Handle(PedidoConfirmadoNotification)
    }

    class ApplicationDbContext {
        +DbSet~Pedido~ Pedidos
        +DbSet~PedidoItem~ PedidoItems
        +DbSet~Product~ Products
        +SaveChangesAsync()
    }

    class Product {
        +int Id
        +string Nombre
        +decimal Precio
        +bool Discontinuado
        +int Cantidad
    }

    class IMediator {
        <<MediatR>>
        +Send()
    }

    class IPublisher {
        <<MediatR>>
        +Publish()
    }

    class INotification {
        <<MediatR>>
    }

    class INotificationHandler {
        <<MediatR>>
        +Handle()
    }

    PedidoController --> IMediator : envía comando
    IMediator --> CrearPedidoHandler : ejecuta
    CrearPedidoHandler --> CrearPedidoCommand
    CrearPedidoHandler --> IPedidoRepository
    CrearPedidoHandler --> IDomainEventDispatcherPedidoConfirmado
    CrearPedidoHandler --> CrearPedidoResult

    Pedido --|> CommonEvent
    Pedido "1" *-- "many" PedidoItem
    Pedido --> FormaPago
    PedidoItem --> Product : ProductoId

    CommonEvent o-- ICommonEvents
    EventPedidoConfirmado ..|> ICommonEvents
    EventPedidoConfirmado --> Pedido

    IDomainEventDispatcherPedidoConfirmado <|.. DomainEventDispatcherPedidoConfirmado
    DomainEventDispatcherPedidoConfirmado --> IPublisher
    DomainEventDispatcherPedidoConfirmado --> PedidoConfirmadoNotification

    PedidoConfirmadoNotification ..|> INotification
    PedidoConfirmadoDescontarStockHandler ..|> INotificationHandler
    PedidoConfirmadoDescontarStockHandler --> PedidoConfirmadoNotification
    IPublisher --> INotificationHandler : publica

    IPedidoRepository <|.. PedidoRepository
    PedidoRepository --> ApplicationDbContext
    ApplicationDbContext --> Pedido
    ApplicationDbContext --> PedidoItem
    ApplicationDbContext --> Product