
using Azure;
using Contract.Dtos.ShareDtos.ReadDtos;
using Contract.Dtos.UsersDtos.ReadDtos;
using Contract.Dtos.UsersDtos.WriteDtos;
using Contract.Users;
using Domain.Houses;
using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrustructure.PersistanceEf.Repos.Users;

public class UserRepo : IUserRepo
{
    private readonly AppDbContext _Db;

    public UserRepo(AppDbContext Db)
    {
        _Db = Db;
    }
    public async Task<Guid> Add(UserWriteDto UserWrite)
    {
        
            var User = new User(UserWrite.WalletId, UserWrite.UserName, UserWrite.Password, UserWrite.FullName, UserWrite.Age, UserWrite.Role);
            _Db.users.Add(User);
            await _Db.SaveChangesAsync();
        return User.Id;
        
       
    }

    public async Task<IReadOnlyList<UserReadDto>> GetUsersOfHous(Guid HousId, int PageSize, int Page)
    {
        var users = await _Db.users.Include(u => u.Shares)
            .ThenInclude(s => s.Hous)
            .Where(u => u.Shares.Any(s => s.HousId == HousId)).Skip((Page - 1) * PageSize).Take(PageSize)
            .Select(u => new UserReadDto(u.Id, u.WalletId,u.UserName,u.Password,u.FullName,u.Age,u.Role))
            .ToListAsync();
        return users;
    }

    public async Task<LoginReadDto> Login(UserLoginWriteDto LoginWriteDto)
    {
        var UserLogin = await _Db.users.
            Where(u=>u.UserName == LoginWriteDto.UserName && u.Password == LoginWriteDto.Password && u.IsDeleted == false)
           .Select(u=>new LoginReadDto(u.Id,u.UserName,u.Role))
           .FirstOrDefaultAsync();
        if (UserLogin == null)
        {
            throw new ArgumentNullException("User Doesnt Exist");
        }
        return UserLogin;
    }

    public async Task Remove(Guid UserId)
    {
        var User = await _Db.users.Where(u => u.Id== UserId).FirstOrDefaultAsync();
        if (User == null)
        {
            throw new ArgumentNullException("User Doesnt Exist");
        }
        User.Remove();
        _Db.users.Update(User);
        await _Db.SaveChangesAsync();
    }
}
