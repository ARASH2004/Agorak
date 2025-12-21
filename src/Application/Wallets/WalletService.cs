
using Contract.Dtos.WaletDtos.ReadDtos;
using Contract.Dtos.WaletDtos.WriteDtos;
using Contract.Wallets;
using Domain.Shared;
using Domain.Wallets.Enum;
namespace Application.Wallets;

public class WalletService : IWalletService
{
    private readonly IWalletRepo _WalletRepo;

    public WalletService(IWalletRepo WalletRepo)
    {
        _WalletRepo = WalletRepo;
    }
    public async Task AddWallet(WalletWriteDto walletWrite)
    {
     await _WalletRepo.AddWallet(walletWrite);   
    }

    public async Task CompletePayment(TransactionWriteDto TransactionWrite)
    {
        try
        {
            await _WalletRepo.CompletePayment(TransactionWrite.TrackingNumber);
            await _WalletRepo.AddTransaction(TransactionWrite);
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task CompleteTransaction(long trackingNumber)
    {
        try
        {
            var Transaction = await _WalletRepo.GetTransaction(trackingNumber); 
            switch (Transaction.type)
            {
                case TransactionType.Deposit:
                    var Charge = new ChargeWalletWriteDto(Transaction.walletId, Transaction.amount);
                    _WalletRepo.ChargeWallet(Charge);
                    break;
            }
            await _WalletRepo.SuccedTransaction(trackingNumber);
        }
        catch(Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task CreatePayment(PaymentWriteDto PaymentWrite)
    {
       await _WalletRepo.CreatePayment(PaymentWrite);
    }

    public Task<PaymentReadDto> GetPaymentByTrackingNumber(long trackingNumber)
    {
        var Payment =  _WalletRepo.GetPaymentByTrackingNumber(trackingNumber);
        if(Payment == null)
        {
            throw new ArgumentNullException("Payment Doesnt Exist");
        }
        return Payment;
    }

    public async Task<WalletReadDto> GetUserWallet(Guid userId)
    {
        try
        {
            return await _WalletRepo.GetUserWallet(userId);
        }
        catch(Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }
}
