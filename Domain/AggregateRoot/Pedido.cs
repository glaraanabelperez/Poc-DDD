/*
Notas didáctica: Simplificada para facilitar el aprendizaje.

Dominio Arquitectura, contiene las reglas del negocio, que pueden cambiar y crecer con el tiempo.
Dominio utiliza contratos (interfaces) para comunicarse con otras capas, 
sin depender de sus implementaciones.

*/
using Common.AggregateManagement;
using Domain.AggregateRoot.Events;
using Domain.ValueObject;
using static Domain.Agregates.PedidoItems;

namespace Domain.AggregateRoot
{
    public class Pedido: CommonEvent
    {
        public int Id { get; private set; }
        public int ClienteId { get; private set; }
        public int _cantTotal { get; private set; }

        private readonly List<PedidoItem> _items = new();
        public IReadOnlyCollection<PedidoItem> Items => _items; //Acceso externo
        public FormaPago FormaPago { get; private set; }
        public bool Confirmado { get; private set; }


        // 1. Constructor privado: impide crear un Pedido "vacío" o inválido con 'new Pedido()'
        // (EF Core puede usarlo internamente para materializar datos desde la BD)
        private Pedido() { }

        private Pedido(int clienteId, List<PedidoItem> items, FormaPago formaPago)
        {
            ClienteId = clienteId;
            _items = items;
            _cantTotal = items.Sum(l => l.Cantidad);   
            FormaPago = formaPago;
        }

        // 2. Método de Fábrica (Factory Method)
        public static Pedido Crear(int clienteId, List<PedidoItem> items, FormaPago pago)
        {
            // A. Validación de invariantes (reglas de negocio)
            if (clienteId == 0)
                throw new Exception("El pedido debe estar asociado a un cliente válido.");

            if (items is null || !items.Any())
                throw new Exception("Un pedido no puede crearse sin artículos.");

            if (items.Sum(l => l.Cantidad) <= 0)
                throw new Exception("La cantidad total del pedido debe ser mayor a cero.");

            // B. Instanciación controlada
            var pedido = new Pedido( clienteId, items, pago);

            return pedido;
        }

    
        public void Confirmar(Pedido pedido) //Confirmacion
        {
            Confirmado = true;
        }

        public void AgregarEvento(Pedido pedido) //Uso de eventos de dominio
        {
            AddCommonEvent(
                new EventPedidoConfirmado(pedido, DateTimeOffset.Now)); //Guarda Evento de la clase padre Agregate
        }


    }
}
