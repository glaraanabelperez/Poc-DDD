using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Agregates
{
    /*
 * PedidoItem:
 * Forma parte del agregado Pedido.
 * Relación de composición: el Pedido contiene y administra sus ítems.
 * Los ítems se modifican a través de la raíz del agregado (Pedido).
 */
    public class PedidoItems
    {
        public class PedidoItem : Entity
        {
            public int ProductoId { get; private set; }

            public int Cantidad { get; private set; }

            public decimal PrecioUnitario { get; private set; }

            private PedidoItem() { }

            public PedidoItem(int productoId, int cantidad, decimal precioUnitario)
            {
                ProductoId = productoId;
                Cantidad = cantidad;
                PrecioUnitario = precioUnitario;
            }
        }
    }
}
