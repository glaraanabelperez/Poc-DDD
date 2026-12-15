using Domain.Agregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infra.Persistence.Configurations;

public class PedidoItemConfiguration : IEntityTypeConfiguration<PedidoItems.PedidoItem>
{
    public void Configure(EntityTypeBuilder<PedidoItems.PedidoItem> builder)
    {
        builder.ToTable("PedidoItems");
        builder.HasKey(item => item.Id);

        builder.Property(item => item.ProductoId)
            .IsRequired();

        builder.Property(item => item.Cantidad)
            .IsRequired();

        builder.Property(item => item.PrecioUnitario)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(item => item.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}