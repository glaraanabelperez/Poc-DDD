using Domain.Agregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infra.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(product => product.Id);

        builder.Property(product => product.Nombre)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(product => product.Precio)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(product => product.Discontinuado)
            .IsRequired();

        builder.Property(product => product.Cantidad)
            .HasColumnName("Cantidad")
            .IsRequired();

        builder.Ignore(product => product.DomainEvents);
    }
}