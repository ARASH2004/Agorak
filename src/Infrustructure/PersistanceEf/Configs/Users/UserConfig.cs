
using Domain.Shares;
using Domain.Users;
using Domain.Wallets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrustructure.PersistanceEf.Configs.Users;

public class UserConfig : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.UserName).IsRequired().HasMaxLength(50);
        builder.HasIndex(u => u.UserName).IsUnique();
        builder.HasMany(u=>u.Shares).WithOne(s=>s.User).HasForeignKey(s=>s.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(u => u.Wallet).WithOne(w => w.User).HasForeignKey<Wallet>(w => w.UserId).OnDelete(DeleteBehavior.NoAction);

    }
}
