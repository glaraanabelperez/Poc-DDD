using Domain.Agregates;

namespace Aplication.DomainEvents;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(Pedido pedido, CancellationToken cancellationToken);
}