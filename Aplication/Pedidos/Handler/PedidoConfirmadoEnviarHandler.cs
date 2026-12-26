using Aplication.Pedidos.Notifications;
using MediatR;

namespace Application.Pedidos.Handler;

public sealed class PedidoConfirmadoEnviarHandler : INotificationHandler<PedidoConfirmadoNotification>
{
    public PedidoConfirmadoEnviarHandler(){}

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