
using Domain.Wallets.Enum;

namespace Contract.Dtos.WaletDtos.WriteDtos;

public record TransactionWriteDto(Guid WalletId,long TrackingNumber ,decimal Amount, TransactionType Type,Guid PaymentId);

