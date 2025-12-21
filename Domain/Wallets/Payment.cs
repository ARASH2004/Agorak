using Domain.Shared;
using Domain.Wallets.Enum;
using static System.Net.Mime.MediaTypeNames;

namespace Domain.Wallets;


public class Payment : BaseEntity
{
    public Guid WalletId { get; private set; }
    public decimal Amount { get; private set; }
    public WalletTransaction Transaction { get; private set; }

    // Gateway-specific fields
    public string GatewayAuthority { get; private set; }
    public long TrackingNumber { get; private set; }
    public PaymentStatus Status { get; private set; }

    // Optional metadata
    public string Description { get; private set; }
    public DateTime? SucceededAt { get; private set; }
    public DateTime? FailedAt { get; private set; }

    public Wallet Wallet { get; private set; }

    private Payment() { } // EF Core

    public Payment(Guid walletId, string GatewayAuthority, long TrackingNumber, decimal amount, string description = null)
    {
        WalletId = walletId;
        this.GatewayAuthority = GatewayAuthority;
        Amount = amount;
        this.TrackingNumber = TrackingNumber;
        Description = description;
        Status = PaymentStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }



    public void MarkAsSucceeded(long trackingNumber)
    {
        if (Status == PaymentStatus.Succeeded)
            return;

        Status = PaymentStatus.Succeeded;
        TrackingNumber = trackingNumber;
        SucceededAt = DateTime.UtcNow;
    }

    public void MarkAsFailed()
    {
        if (Status == PaymentStatus.Succeeded)
            throw new InvalidOperationException("Cannot fail a succeeded payment");

        Status = PaymentStatus.Failed;
        FailedAt = DateTime.UtcNow;
    }

}

