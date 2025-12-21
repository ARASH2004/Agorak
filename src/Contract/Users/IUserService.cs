
using Contract.Dtos.UsersDtos.ReadDtos;
using Contract.Dtos.UsersDtos.WriteDtos;

namespace Contract.Users;

public interface IUserService 
{
    Task RegisterUser(UserWriteDto UserWrite);
    Task SingOut(Guid UserId);
    Task<LoginReadDto> Login(UserLoginWriteDto LoginWriteDto);

}


