using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Pedidos.Dto
{
    public record CrearPedidoItemDto(
       int ProductoId,
       int Cantidad,
       decimal PrecioUnitario
   );
}
