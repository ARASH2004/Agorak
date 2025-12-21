
using Domain.Users.Enum;

namespace Contract.Dtos.UsersDtos.ReadDtos;

public record LoginReadDto(Guid UserId,string UserName ,Role Role);
