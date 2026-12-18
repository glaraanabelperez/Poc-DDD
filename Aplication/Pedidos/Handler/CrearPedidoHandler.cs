using Aplication.DomainEvents;
using Aplication.Pedidos.Command;
using Aplication.Pedidos.Interface;
using Domain.Agregates;
using MediatR;
using static Domain.Agregates.PedidoItems;

namespace Application.Pedidos.Handler;

/*
IRequestHandler: define el contrato, establece qué solicitud recibe 
(IRequest<Command + Result>) y qué tipo de respuesta debe devolver.

Se utiliza este contrato para identificar el Handler correspondiente. La clase (handler) 
depende del contrato y no de una implementación concreta (DIP), 
no instancia niguna clase dentro de si misma. Mediante DI se proporciona 
la instancia correspondiente.

En el flujo: se envía una instancia de CrearPedidoCommand. MediatR identifica 
qué Handler implementa el contrato para ese Command (CrearPedidoHandler) y lo ejecuta.
 */
public class CrearPedidoHandler: IRequestHandler<CrearPedidoCommand, CrearPedidoResult>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _domainEventDispatcher;
    public CrearPedidoHandler(IPedidoRepository pedidoRepository,IUnitOfWork unitOfWork,
        IDomainEventDispatcher domainEventDispatcher)
    {
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
        _domainEventDispatcher = domainEventDispatcher;
    }

 
    public async Task<CrearPedidoResult> Handle( CrearPedidoCommand request, CancellationToken cancellationToken)
    {
        // 1. Crear el pedido
        var pedido = new Pedido(request.formaPago);

        // 2. Agregar sus ítems
        foreach (var item in request.Items)
        {
            var pedidoItem = new PedidoItem(
                item.ProductoId,
                item.Cantidad);

            pedido.AgregarItem(pedidoItem);
        }


        // 3. Guardar el pedido
        var entity = await _pedidoRepository.AddAsync(pedido, cancellationToken);

        // 4. Se registra el evento usando AddDomainEvent()
        pedido.Confirmar(pedido);
        pedido.AgregarEvento(pedido);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        // 5.Despacho del evento
        await _domainEventDispatcher.DispatchAsync(pedido, cancellationToken);


        pedido.ClearDomainEvents();



        // 6. Devolver el resultado
        return new CrearPedidoResult(pedido.Id);

    }
}