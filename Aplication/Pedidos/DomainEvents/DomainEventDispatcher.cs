using Aplication.Pedidos.Notifications;
using Domain.Agregates;
using Domain.Agregates.Events;
using MediatR;

namespace Aplication.DomainEvents;

public sealed class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IPublisher _publisher;

    public DomainEventDispatcher(IPublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task DispatchAsync(
        Pedido pedido,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pedido);

        foreach (var domainEvent in pedido.DomainEvents.ToArray())
        {
            if (domainEvent is not PedidoConfirmadoDomainEvent)
            {
                throw new NotSupportedException(
                    $"No hay un mapeo para el evento {domainEvent.GetType().Name}.");
            }

            await _publisher.Publish(
                new PedidoConfirmadoNotification(pedido),
                cancellationToken);
        }

        pedido.ClearDomainEvents();
    }
}