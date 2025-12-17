
using Domain.Shares;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrustructure.PersistanceEf.Configs.Shares;

public class ShareConfig : IEntityTypeConfiguration<Share>
{
    public void Configure(EntityTypeBuilder<Share> builder)
    {
        builder.HasKey(s=>s.Id);
        builder.Property(s=>s.BuyedPrice).IsRequired().HasMaxLength(300);
    }
}
