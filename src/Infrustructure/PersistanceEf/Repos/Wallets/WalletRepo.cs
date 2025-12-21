using Contract.Dtos.WaletDtos.ReadDtos;
using Contract.Dtos.WaletDtos.WriteDtos;
using Domain.Shared;
using Domain.Wallets;
using Microsoft.EntityFrameworkCore;
using Contract.Wallets;
namespace Infrustructure.PersistanceEf.Repos.Wallets;

public class WalletRepo : IWalletRepo
{
    private readonly AppDbContext _Db;

    public WalletRepo(AppDbContext Db)
    {
        this._Db = Db;
    }
    public async Task AddTransaction(TransactionWriteDto TransactionWrite)
    {
       var transaction = new WalletTransaction(TransactionWrite.WalletId,
                                               TransactionWrite.Amount,
                                               TransactionWrite.Type,
                                               TransactionWrite.PaymentId,
                                               TransactionWrite.TrackingNumber);
        _Db.walletTransactions.Add(transaction);
        await _Db.SaveChangesAsync();
    }

    public async Task AddWallet(WalletWriteDto WalletWrite)
    {
        var Wallet = new Wallet(WalletWrite.UserId, WalletWrite.Balance);
        _Db.wallets.Add(Wallet);
        await _Db.SaveChangesAsync();
    }

    public async Task ChargeWallet(ChargeWalletWriteDto ChargeWalletWrite)
    {
        var Wallet = await _Db.wallets.FirstOrDefaultAsync(w=>w.Id == ChargeWalletWrite.WalletId && w.IsDeleted == false);
        Wallet.Deposit(ChargeWalletWrite.Amount);
        _Db.wallets.Update(Wallet);
        await _Db.SaveChangesAsync();
    }

    public async Task CompletePayment(long TrackingNumber)
    {
     var Payment= await _Db.Payments.Where(p=>p.TrackingNumber == TrackingNumber).FirstOrDefaultAsync();
     if (Payment == null)
        {
            throw new ArgumentNullException("Payment Doesnt Exist");
        }
        Payment.MarkAsSucceeded(TrackingNumber);
        _Db.Payments.Update(Payment);
        await _Db.SaveChangesAsync();
    }

   

    public async Task<PaymentReadDto> CreatePayment(PaymentWriteDto PaymentWrite)
    {
        var Payment = new Payment(PaymentWrite.walletId,
            PaymentWrite.GatewayAuthority,
            PaymentWrite.TrackingNumber, 
            PaymentWrite.amount,
            PaymentWrite.description);
        _Db.Payments.Add(Payment);
        await _Db.SaveChangesAsync();
        return new PaymentReadDto(Payment.Id,
            Payment.WalletId,
            Payment.GatewayAuthority,
            Payment.TrackingNumber,
            PaymentWrite.amount, 
            PaymentWrite.description);

    }

    public async Task FailTransaction(long TrackingNumber)
    {
        var Transaction = await _Db.walletTransactions.Where(t => t.TrackingNumber == TrackingNumber && t.IsDeleted == false)
           .FirstOrDefaultAsync();
        if (Transaction == null)
        {
            throw new ArgumentNullException("Transaction Doesnt Exist");
        }
        Transaction.MarkFailed();
        _Db.walletTransactions.Update(Transaction);
        await _Db.SaveChangesAsync();
    }

    public Task<PaymentReadDto> GetPaymentByTrackingNumber(long trackingNumber)
    {
            return _Db.Payments.Where(p => p.TrackingNumber == trackingNumber && p.IsDeleted == false)
                .Select(p => new PaymentReadDto(
                    p.Id,
                    p.WalletId,
                    p.GatewayAuthority,
                    p.TrackingNumber,
                    p.Amount,
                    p.Description)).FirstOrDefaultAsync();
    }

    public async Task<TransactionReadDto> GetTransaction(long TrackingNumber)
    {
        var Transaction = await _Db.walletTransactions.Where(t => t.TrackingNumber == TrackingNumber && t.IsDeleted == false)
            .Select(t=>new TransactionReadDto(
                t.Id,
                t.WalletId,
                t.TrackingNumber,
                t.Amount,
                t.Type,
                t.IsSucceed,
                t.PaymentId))
            .FirstOrDefaultAsync();
        if (Transaction == null)
        {
            throw new ArgumentNullException("Transaction Doesnt Exist");
        }
        return Transaction;
    }

    public async Task<WalletReadDto> GetUserWallet(Guid UserId)
    {
        var Wallet = await _Db.wallets.Include(w=>w.Transactions.Where(wt=>wt.IsDeleted == false)
        ).Where(w=>w.UserId == UserId && w.IsDeleted == false)
            .Select(w=>new WalletReadDto( 
             w.Id,
             w.UserId,
             w.Balance,
             w.Transactions.Select(wt=> new TransactionReadDto(
                 wt.Id,
                 wt.WalletId,
                 wt.TrackingNumber,
                 wt.Amount,
                 wt.Type,
                 wt.IsSucceed,
                 wt.PaymentId
                 )).ToList()
                )).FirstOrDefaultAsync();
        if (Wallet == null)
        {
            throw new ArgumentNullException("Wallet Doesnt Exist");
        }
        return Wallet;
    }

    public async Task<WalletReadDto> GetWalletById(Guid WalletId)
    {
        return await _Db.wallets.Where(w=>w.IsDeleted == false && w.Id == WalletId)
            .Select(w=> new WalletReadDto(
            w.Id,
            w.UserId,
            w.Balance,
            w.Transactions.Select(t=>new TransactionReadDto( 
                t.Id,
                t.WalletId,
                t.TrackingNumber,
                t.Amount,
                t.Type,
                t.IsSucceed,
                t.PaymentId)).ToList())).FirstOrDefaultAsync();
    }

    public async Task SuccedTransaction(long TrackingNumber)
    {
        var Transaction = await _Db.walletTransactions.Where(t=>t.TrackingNumber == TrackingNumber && t.IsDeleted == false)
            .FirstOrDefaultAsync();
        if (Transaction == null)
        {
            throw new ArgumentNullException("Transaction Doesnt Exist");
        }
        Transaction.MarkSucceeded();
        _Db.walletTransactions.Update(Transaction);
        await _Db.SaveChangesAsync();
    }

    public async Task WithdrowWallet(WithdrowWalletWriteDto WithdrowWalletWrite)
    {
        var Wallet = await _Db.wallets.FirstOrDefaultAsync(w=>w.Id == WithdrowWalletWrite.walletId && w.IsDeleted ==false);
        Wallet.Withdraw(WithdrowWalletWrite.Amount);
        _Db.wallets.Update(Wallet);
        await _Db.SaveChangesAsync();
    }
}
