using Domain.AggregateRoot;

namespace Aplication.Pedidos.Interface
{
    public interface IPedidoRepository
    {
       public Task<int> AddAsync(Pedido pedido, CancellationToken cancellationToken);
    }
}
