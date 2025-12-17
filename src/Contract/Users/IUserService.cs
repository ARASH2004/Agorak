
using Contract.Dtos.UsersDtos.WriteDtos;

namespace Contract.Users;

public interface IUserService 
{
    Task RegisterUser(UserWriteDto UserWrite);
    Task SingOut(Guid UserId);
    Task ChangeRole(UserRoleUpdateWriteDto UserRoleUpdateWrite);

}


