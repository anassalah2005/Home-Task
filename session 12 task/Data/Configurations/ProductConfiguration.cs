using HomeTaskSession12.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeTaskSession12.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(product => product.Id);

        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(product => product.Sku)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(product => product.Sku)
            .IsUnique();

        builder.Property(product => product.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(product => product.CreatedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(product => product.Status)
            .HasConversion<string>()
            .IsRequired();
    }
}
