using Aplication.Pedidos.Dto;
using Domain.ValueObject;
using MediatR;

namespace Aplication.Pedidos.Command
{

    public record CrearPedidoCommand(int clienteId, List<CrearPedidoItemDto> Items, FormaPago formaPago ) 
        : IRequest<CrearPedidoResult>;
}
