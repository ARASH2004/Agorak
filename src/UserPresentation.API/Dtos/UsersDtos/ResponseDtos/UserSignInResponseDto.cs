using Domain.Users.Enum;

namespace UserPresentation.API.Dtos.UsersDtos.ResponseDtos;

public record UserSignInResponseDto(Guid Id, Guid WalletId, string UserName, string Password, string FullName, int Age, Role Role);
