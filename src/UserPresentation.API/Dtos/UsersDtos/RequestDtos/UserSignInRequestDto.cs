

using Domain.Users.Enum;

namespace Contract.Dtos.UsersDtos.WriteDtos;

public record UserSignInRequestDto(Guid WalletId, string UserName, string Password, string FullName, int Age, Role Role);
