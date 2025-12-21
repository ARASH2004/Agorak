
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
        Task<TransactionReadDto> GetTransaction(long TrackingNumber);
        Task SuccedTransaction(long TrackingNumber);
        Task FailTransaction(long TrackingNumber);
        Task AddWallet(WalletWriteDto WalletWrite);
        Task<WalletReadDto> GetUserWallet(Guid UserId);
        Task<WalletReadDto> GetWalletById(Guid WalletId);
        Task ChargeWallet(ChargeWalletWriteDto ChargeWalletWrite);
        Task WithdrowWallet(WithdrowWalletWriteDto WithdrowWalletWrite);
        Task<PaymentReadDto> GetPaymentByTrackingNumber(long trackingNumber);
    }
}
