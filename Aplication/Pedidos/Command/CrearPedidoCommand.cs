using Aplication.Pedidos.Dto;
using Domain.ValueObject;
using MediatR;

namespace Aplication.Pedidos.Command
{

    public record CrearPedidoCommand(FormaPago formaPago ,List<CrearPedidoItemDto> Items ) 
        : IRequest<CrearPedidoResult>;
}
