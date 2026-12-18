using Common.Entidad;
using Domain.Agregates;

namespace Aplication.Pedidos.Interface
{
    public interface IPedidoRepository
    {
       public Task<Entity> AddAsync(Pedido pedido, CancellationToken cancellationToken);
    }
}
