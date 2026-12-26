
namespace Domain.Agregates
{

    public class PedidoItems
    {
        public class PedidoItem
        {
            public int Id { get; private set; }

            public int ProductoId { get; private set; }

            public int Cantidad { get; private set; }


            private PedidoItem() { }

            public PedidoItem(int productoId, int cantidad)
            {
                ProductoId = productoId;
                Cantidad = cantidad;
            }

            public void ActualizarCantidad(int nuevaCantidad)
            {
                Cantidad = nuevaCantidad;
            }
        }
    }
}
