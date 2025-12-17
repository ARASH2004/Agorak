using Domain.Wallets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrustructure.PersistanceEf.Configs.Wallets;

public class WalletConfigs : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w=>w.Balance).IsRequired();
        builder.HasMany(w=>w.Transactions).WithOne(wt=>wt.Wallet).HasForeignKey(wt=>wt.WalletId);
        builder.HasMany(w => w.Payments).WithOne(p => p.Wallet).HasForeignKey(p => p.WalletId);

    }
}
