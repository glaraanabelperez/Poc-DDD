using Aplication.Pedidos.Notifications;
using Domain.AggregateRoot;
using Domain.AggregateRoot.Events;
using MediatR;

namespace Aplication.DomainEventDispatcher;

public sealed class DomainEventDispatcherPedidoConfirmado : IDomainEventDispatcherPedidoConfirmado
{
    private readonly IPublisher _publisher;

    public DomainEventDispatcherPedidoConfirmado(IPublisher publisher)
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
            if (domainEvent is not EventPedidoConfirmado)
            {
                throw new NotSupportedException(
                    $"No hay un mapeo para el evento {domainEvent.GetType().Name}.");
            }

            await _publisher.Publish(
                new PedidoConfirmadoNotification(pedido),
                cancellationToken);
        }

        pedido.ClearCommonEvents();
    }


}