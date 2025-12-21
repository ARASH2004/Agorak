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
        builder.HasOne(t => t.Wallet)
            .WithMany(w => w.Transactions).HasForeignKey(t => t.WalletId)
            .OnDelete(DeleteBehavior.NoAction); 
        builder.HasOne(t => t.payment).WithOne(p=>p.Transaction)
            .HasForeignKey<WalletTransaction>(t => t.PaymentId).OnDelete(DeleteBehavior.NoAction);
    }
}
