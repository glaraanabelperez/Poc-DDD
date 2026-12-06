using Aplication.Pedidos.Command;
using Aplication.Pedidos.Interface;
using Common;
using Domain.Agregates;
using Domain.Agregates.Events;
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

    public CrearPedidoHandler(IPedidoRepository pedidoRepository,IUnitOfWork unitOfWork)
    {
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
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
        var pedido = new Pedido(
            new FormaPago(request.FormaPago));

        // 2. Agregar sus ítems
        foreach (var item in request.Items)
        {
            var pedidoItem = new PedidoItem(
                item.ProductoId,
                item.Cantidad,
                item.PrecioUnitario);

            pedido.AgregarItem(pedidoItem);
        }
      

        // 3. Guardar el pedido
        //Proxima imple en Proyect Infra para conexion BBDD

        //var entity  = await _pedidoRepository.AddAsync(pedido,cancellationToken);
        //pedido.Confirmar(pedido.Id);

        //Proxima imple en Proyect Infra para conexion BBDD
        //await _unitOfWork.SaveChangesAsync(
        //    cancellationToken);


        /* Nota Didactica:
         * Se usa Pedido.Confirmar() definido en Dominio y se registra el evento usando AddDomainEvent()
         * definido en AggregateRoot (Common).
         * Application: recupera los eventos acumulados en pedido.DomainEvents.
         * Application: los publica mediante MediatR.Publish(), para que les llegue a otro handler, 
         * que tal vez pro ejemplo deban como responsabilidad , usar un repositorio de infra y 
         * sacar de la bbdd el stock. Siempre es el mismo flujo finalmente, peor con cada 
         * responsabilidad desacoplada.           
        */
        pedido.Confirmar(0);


        // Obtener eventos generados por el agregado, para proximamente guardarlos en el handler de stock-
        var eventos = pedido.DomainEvents;

        // Simular Dispatcher
        foreach (var evento in eventos)
        {
            if (evento is PedidoConfirmadoEvent confirmado)
            {
                Console.WriteLine($"evento: {confirmado.OccurredOn}");
                Console.WriteLine($"eventos: {confirmado.ProductoId}");
            }

        }

        
        pedido.ClearDomainEvents();



        // 4. Devolver el resultado
        return new CrearPedidoResult(0,pedido.Total);

    }
}