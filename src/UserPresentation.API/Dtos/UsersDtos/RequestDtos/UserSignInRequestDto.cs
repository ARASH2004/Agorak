using Domain.Users.Enum;

namespace UserPresentation.API.Dtos.UsersDtos.RequestDtos;

public record UserSignInRequestDto(Guid WalletId, string UserName, string Password, string FullName, int Age, Role Role);
