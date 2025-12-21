
using Domain.Houses;
using Domain.Shares;
using Domain.Users;
using Domain.Wallets;
using Microsoft.EntityFrameworkCore;

namespace Infrustructure.PersistanceEf;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Hous> Houses { get; set; }
    public DbSet<Share> Shares { get; set; }
    public DbSet<User> users { get; set; }
    public DbSet<Wallet> wallets { get; set; }
    public DbSet<WalletTransaction> walletTransactions { get; set; }
    public DbSet<Payment> Payments { get; set; }
    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
