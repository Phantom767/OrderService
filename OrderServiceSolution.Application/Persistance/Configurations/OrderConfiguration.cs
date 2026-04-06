using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderServiceSolution.Domain;

namespace OrderServiceSolution.Application.Persistance.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId);

        builder.HasMany(x => x.Products)
            .WithMany();
        
        builder.Property(x => x.TotalAmount)
            .HasPrecision(18, 2);
        
        builder.Property(x => x.Status);
    }
}
