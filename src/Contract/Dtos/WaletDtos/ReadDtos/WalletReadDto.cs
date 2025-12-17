
using System.Transactions;

namespace Contract.Dtos.WaletDtos.ReadDtos;

public record WalletReadDto(Guid WalletId,Guid UserId, decimal Balance,List<TransactionReadDto> Transactions);

