
using Domain.Users.Enum;

namespace Contract.Dtos.UsersDtos.WriteDtos;

public record UserRoleUpdateWriteDto(Guid UserId,Role Role);
