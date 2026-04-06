using System.Diagnostics.CodeAnalysis;
using DeliveryService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliveryService.Api.Persistance;

public class DeliveryDbContext :  DbContext
{
    [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
    [RequiresDynamicCode("Members annotated with 'RequiresDynamicCodeAttribute' require dynamic access otherwise can break functionality when trimming application code")]
    public DeliveryDbContext(DbContextOptions<DeliveryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Delivery> Deliveries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Address).IsRequired();
        });
    }
}