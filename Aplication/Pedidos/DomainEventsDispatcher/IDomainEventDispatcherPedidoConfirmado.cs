using Domain.AggregateRoot;

namespace Aplication.DomainEventDispatcher;

public interface IDomainEventDispatcherPedidoConfirmado
{
    Task DispatchAsync(Pedido pedido, CancellationToken cancellationToken);
}