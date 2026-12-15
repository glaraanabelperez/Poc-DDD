using Aplication.DomainEvents;
using Aplication.Pedidos.Command;
using Aplication.Pedidos.Interface;
using Domain.Agregates;
using Domain.ValueObject;
using MediatR;
using static Domain.Agregates.PedidoItems;

namespace Application.Pedidos.Handler;

/*
MediatR: Libreria
IRequestHandler: Define el contrato que debe implementar el Handler.
Establece qué tipo de solicitud recibe y qué tipo de respuesta devuelve.

MediatR utiliza este contrato para identificar el Handler correspondiente.
DI proporciona la instancia del Handler y sus dependencias.

CrearPedidoResult:
Debe coincidir con el tipo de respuesta declarado por
CrearPedidoCommand mediante IRequest<CrearPedidoResult>.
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

    /*
    Handle:
    Método definido en el contrato IRequestHandler.
    Se implementa para ejecutar la lógica correspondiente al Command.

    request: contiene los datos recibidos por el Command.
    cancellationToken: permite cancelar la operación.
    */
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

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        // 5.Despacho del evento
        await _domainEventDispatcher.DispatchAsync(pedido, cancellationToken);


        pedido.ClearDomainEvents();



        // 6. Devolver el resultado
        return new CrearPedidoResult(pedido.Id,pedido.Total);

    }
}