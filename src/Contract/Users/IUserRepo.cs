
using Contract.Dtos.UsersDtos.ReadDtos;
using Contract.Dtos.UsersDtos.WriteDtos;
using Domain.Users;
namespace Contract.Users;

public interface IUserRepo
{      
    Task<Guid> Add(UserWriteDto UserWrite);
    Task Remove(Guid UserId);
    Task<LoginReadDto> Login(UserLoginWriteDto LoginWriteDto);
    Task<IReadOnlyList<UserReadDto>> GetUsersOfHous(Guid HousId,int PageSize,int Page);    
}
