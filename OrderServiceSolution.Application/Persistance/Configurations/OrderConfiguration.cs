using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderServiceSolution.Domain;

namespace OrderServiceSolution.Application.Persistance.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.CustomerName)
            .HasMaxLength(100)
            .IsRequired();
        
        builder.Property(x => x.TotalAmount)
            .HasPrecision(18, 2);
    }
}
