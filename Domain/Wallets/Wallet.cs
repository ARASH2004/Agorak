
using Domain.Shared;
using Domain.Users;

namespace Domain.Wallets;

public class Wallet:BaseEntity
{
    public Wallet(Guid UserId, decimal Balance)
    {
        this.UserId = UserId;
        this.Balance = Balance;
    }

    public Guid UserId { get;private set; }
    public decimal Balance { get; private set; }
    public virtual List<WalletTransaction> Transactions { get; private set; }
    public virtual List<Payment> Payments { get; private set; }
    public User User { get; private set; }

    public void Deposit(decimal Amount)
    {
        this.Balance += Amount;
        this.UpdatedAt= DateTime.UtcNow;
    }
    public void Withdraw(decimal Amount)
    {
        if (this.Balance > Amount)
        {
            this.Balance -= Amount;
            this.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            throw new ArgumentOutOfRangeException("You Dont Have Enough Money");
        }
    }
}

