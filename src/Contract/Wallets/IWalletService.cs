
using Contract.Dtos.WaletDtos.ReadDtos;
using Contract.Dtos.WaletDtos.WriteDtos;
using Domain.Shared;

namespace Contract.Wallets;

public interface IWalletService
{
    Task<long> CreatePayment(Payment payment);
     Task CompletePayment(TransactionWriteDto TransactionWrite); 
    Task CompleteTransaction(long trackingNumber); 
     Task AddWallet(WalletWriteDto walletWrite); 
     Task<WalletReadDto> GetUserWallet(Guid userId); 
}
