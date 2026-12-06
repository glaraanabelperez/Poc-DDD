/*
Notas didáctica: Simplificada para facilitar el aprendizaje.

Dominio Arquitectura, contiene las reglas del negocio, que pueden cambiar y crecer con el tiempo.
Dominio utiliza contratos (interfaces) para comunicarse con otras capas, 
sin depender de sus implementaciones.
Si las implementaciones de esos contratos cambian, 
se modifican las capas correspondientes sin necesidad de modificar Dominio, 
siempre que se mantenga el contrato.
Esto permite una arquitectura desacoplada, basada en reglas de negocio cambiantes y crecientes, 
y en un lenguaje ubicuo que representa los conceptos del negocio.

*/
using Common;
using Domain.Agregates;
using Domain.Agregates.Events;
using Domain.ValueObject;
using static Domain.Agregates.PedidoItems;

namespace Domain.Agregates
{
    public class Pedido: AgregateRoot
    {
        private readonly List<PedidoItem> _items = new();
        public IReadOnlyCollection<PedidoItem> Items => _items; //Acceso externo
        public FormaPago FormaPago { get; private set; }
        public bool Confirmado { get; private set; }
        public decimal Total => _items.Sum(item => item.Cantidad * item.PrecioUnitario); //

        public Pedido(FormaPago formaPago) 
        {
            FormaPago = formaPago;
        }   
        public void AgregarItem(PedidoItem item) 
        {
            _items.Add(item);
        }

    
        public void Confirmar(int id) //Confirmacion y uso de eventos de dominio
        {
            Confirmado = true;
            AddDomainEvent(
                new PedidoConfirmadoEvent(id, DateTimeOffset.Now)); //Guarda Evento de la clase padre Agregate
        }

        


    }
}
