
using Contract.Dtos.UsersDtos.ReadDtos;
using Contract.Dtos.UsersDtos.WriteDtos;
using Contract.Users;

namespace Application.Users;

public class UserServices : IUserService
{
    private readonly IUserRepo _UserRepo;

    public UserServices(IUserRepo UserRepo)
    {
        _UserRepo = UserRepo;
    }
    public async Task<LoginReadDto> Login(UserLoginWriteDto LoginWriteDto)
    {
        try
        {
            return await _UserRepo.Login(LoginWriteDto);
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task RegisterUser(UserWriteDto UserWrite)
    {
        await _UserRepo.Add(UserWrite);
    }

    public async Task SingOut(Guid UserId)
    {
       await _UserRepo.Remove(UserId);
    }
}
