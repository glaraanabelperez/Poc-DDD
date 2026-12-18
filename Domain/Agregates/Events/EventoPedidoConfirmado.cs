using Common.Eventos;

namespace Domain.Agregates.Events
{
    public record EventoPedidoConfirmado(
                 Pedido Pedido,
                 DateTimeOffset OccurredOn
            ) : IDomainEvents;
}
