using Aplication.DomainEventDispatcher;
using Aplication.Pedidos.Command;
using Aplication.Pedidos.Interface;
using Domain.AggregateRoot;
using MediatR;
using static Domain.Agregates.PedidoItems;

namespace Application.Pedidos.Handler;


public class CrearPedidoHandler: IRequestHandler<CrearPedidoCommand, CrearPedidoResult>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IDomainEventDispatcherPedidoConfirmado _domainEventDispatcher;
    public CrearPedidoHandler(IPedidoRepository pedidoRepository,IDomainEventDispatcherPedidoConfirmado domainEventDispatcher)
    {
        _pedidoRepository = pedidoRepository;
        _domainEventDispatcher = domainEventDispatcher;
    }

 
    public async Task<CrearPedidoResult> Handle( CrearPedidoCommand request, CancellationToken cancellationToken)
    {

        // Transformar los items del comando a entidades/value objects del dominio
        var lineas = request.Items
            .Select(i => new PedidoItem(i.ProductoId, i.Cantidad))
            .ToList();

        var pedido = Pedido.Crear(request.clienteId, lineas, request.formaPago);


        var entity = await _pedidoRepository.AddAsync(pedido, cancellationToken);

        pedido.Confirmar(pedido);
        pedido.AgregarEvento(pedido);

        await _domainEventDispatcher.DispatchAsync(pedido, cancellationToken);


        pedido.ClearCommonEvents();



        // Devolver el resultado
        return new CrearPedidoResult(pedido.Id);

    }
}