using Domain.Agregates;
using Domain.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infra.Persistence.Configurations;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");
        builder.HasKey(pedido => pedido.Id);

        builder.Property(pedido => pedido.Confirmado)
            .IsRequired();

        builder.Property(pedido => pedido.FormaPago)//*Value Object
            .HasConversion(
                formaPago => formaPago.Tipo,
                tipo => new FormaPago(tipo))
            .HasColumnName("FormaPago")
            .HasMaxLength(50)
            .IsRequired();

        builder.Ignore(pedido => pedido.Total);
        builder.Ignore(pedido => pedido.DomainEvents);

        builder.HasMany(pedido => pedido.Items)
            .WithOne()
            .HasForeignKey("PedidoId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(pedido => pedido.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}