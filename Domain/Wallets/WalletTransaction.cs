
using Domain.Shared;
using Domain.Wallets.Enum;

namespace Domain.Wallets;

public class WalletTransaction:BaseEntity
{
    public Guid WalletId { get;private set; }
    public decimal Amount { get;private set; }
    public long TrackingNumber { get;private set; }
    public TransactionType Type { get;private set; }
    public bool IsSucceed { get; private set; } 
    public Guid PaymentId { get; private set; }
    public Payment payment { get; set; }
    public Wallet Wallet { get; set; }

    private WalletTransaction() { } 
public WalletTransaction(Guid WalletId, decimal Amount, TransactionType Type, Guid PaymentId,long TrackingNumber)
{ 
     this.WalletId = WalletId;
     this.Amount = Amount; 
     this.Type = Type;
     this.PaymentId = PaymentId;
     this.IsSucceed = false; 
     this.TrackingNumber = TrackingNumber;
    }
public void MarkSucceeded() => IsSucceed = true;
public void MarkFailed() => IsSucceed = false;

}
