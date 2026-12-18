using Aplication.Pedidos.Interface;
using Common.Entidad;
using Domain.Agregates;
using Infra.Persistence;

namespace Infra
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly ApplicationDbContext _context;

        public PedidoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Entity> AddAsync(Pedido pedido, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(pedido);

            await _context.Pedidos.AddAsync(pedido, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return pedido;
        }
    }
}