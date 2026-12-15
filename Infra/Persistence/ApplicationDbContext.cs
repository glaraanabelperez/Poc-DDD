using Aplication.Pedidos.Interface;
using Domain.Agregates;
using Microsoft.EntityFrameworkCore;
using static Domain.Agregates.PedidoItems;

namespace Infra.Persistence;

public class ApplicationDbContext : DbContext, IUnitOfWork
{
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<PedidoItem> PedidoItems => Set<PedidoItem>();
    public DbSet<Product> Products => Set<Product>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}