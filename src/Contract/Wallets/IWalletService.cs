
using Contract.Dtos.WaletDtos.ReadDtos;
using Contract.Dtos.WaletDtos.WriteDtos;
using Domain.Shared;

namespace Contract.Wallets;

public interface IWalletService
{
    Task CreatePayment(PaymentWriteDto PaymentWrite);
     Task CompletePayment(TransactionWriteDto TransactionWrite); 
    Task CompleteTransaction(long trackingNumber); 
     Task AddWallet(WalletWriteDto walletWrite); 
     Task<WalletReadDto> GetUserWallet(Guid userId);
    Task<PaymentReadDto> GetPaymentByTrackingNumber(long trackingNumber);
}
