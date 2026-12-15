using Common;

namespace Domain.Agregates.Events
{
    public record PedidoConfirmadoDomainEvent(
                 Pedido Pedido,
                 DateTimeOffset OccurredOn
            ) : IDomainEvents;
}
