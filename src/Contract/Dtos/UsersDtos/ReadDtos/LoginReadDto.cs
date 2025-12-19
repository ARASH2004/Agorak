
using Domain.Users.Enum;

namespace Contract.Dtos.UsersDtos.ReadDtos;

public record LoginReadDto(string UserName ,Role Role );
