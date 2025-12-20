using Contract.Dtos.WaletDtos.ReadDtos;
using System.Transactions;

namespace UserPresentation.API.Dtos.WaletDtos.ResponseDtos;

public record WalletResponseDto(Guid WalletId,Guid UserId, decimal Balance,List<TransactionReadDto> Transactions);

