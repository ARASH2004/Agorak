
using Domain.Houses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrustructure.PersistanceEf.Configs.Houses;

public class HousConfig : IEntityTypeConfiguration<Hous>
{
    public void Configure(EntityTypeBuilder<Hous> builder)
    {
        builder.HasKey(h=>h.Id);
        builder.Property(h=>h.Name).IsRequired().HasMaxLength(100);
        builder.Property(h=>h.City).IsRequired().HasMaxLength(150);
        builder.Property(h => h.Location).IsRequired().HasMaxLength(300);
        builder.HasMany(h=>h.Shares).WithOne(s=>s.Hous).HasForeignKey(s=>s.HousId).OnDelete(DeleteBehavior.ClientNoAction);
    }
}
