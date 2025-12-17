
using Contract.Dtos.WaletDtos.ReadDtos;
using Contract.Dtos.WaletDtos.WriteDtos;
using Domain.Shared;
using Domain.Wallets;

namespace Contract.Wallets
{
    public interface IWalletRepo
    {
        Task<PaymentReadDto> CreatePayment(PaymentWriteDto PaymentWrite);
        Task CompletePayment(long TrackingNumber);
        Task AddTransaction(TransactionWriteDto TransactionWrite);
        Task SuccedTransaction(long TrackingNumber);
        Task AddWallet(WalletWriteDto WalletWrite);
        Task<WalletReadDto> GetUserWallet(Guid UserId);
    }
}
