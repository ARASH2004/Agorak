
using Domain.Users.Enum;

namespace Contract.Dtos.UsersDtos.ReadDtos;

public record UserReadDto(Guid Id, Guid WalletId, string UserName, string Password, string FullName, int Age, Role Role);
