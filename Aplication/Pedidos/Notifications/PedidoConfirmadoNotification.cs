using Domain.Agregates;
using MediatR;

namespace Aplication.Pedidos.Notifications;

public sealed record PedidoConfirmadoNotification(Pedido Pedido) : INotification;