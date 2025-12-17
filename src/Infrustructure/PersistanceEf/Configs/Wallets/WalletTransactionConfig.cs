using Domain.Wallets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrustructure.PersistanceEf.Configs.Wallets;

public class WalletTransactionConfig : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> builder)
    {
       builder.HasKey(t => t.Id);
       builder.Property(t=>t.Amount).IsRequired();
       builder.Property(t=>t.Type).IsRequired();
    }
}
