using Common.Eventos;
using Domain.AggregateRoot;

namespace Domain.AggregateRoot.Events
{
    public record EventPedidoConfirmado(
                 Pedido Pedido,
                 DateTimeOffset OccurredOn
            ) : ICommonEvents;
}
