using Aplication.Pedidos.Interface;
using Aplication.Pedidos.Notifications;
using MediatR;

namespace Application.Pedidos.Handler;

public sealed class DescontarStockHandler : INotificationHandler<PedidoConfirmadoNotification>
{
    public DescontarStockHandler(){}

    public async Task Handle(

        PedidoConfirmadoNotification notification,
        CancellationToken cancellationToken)
    {
        foreach (var item in notification.Pedido.Items)
        {
            Console.WriteLine(item);

            // Next Task Invocar Repositorio para descontar stock
        }

    }
}