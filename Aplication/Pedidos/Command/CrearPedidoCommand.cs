using Aplication.Pedidos.Dto;
using MediatR;

namespace Aplication.Pedidos.Command
{

    public record CrearPedidoCommand( string FormaPago, List<CrearPedidoItemDto> Items ) : IRequest<CrearPedidoResult>;
}
