
using Domain.Wallets.Enum;

namespace Contract.Dtos.WaletDtos.ReadDtos;

public record TransactionReadDto(Guid TransactionId ,Guid walletId,long TrackingNumber, decimal amount, TransactionType type, bool isSucceed, Guid paymentId);

