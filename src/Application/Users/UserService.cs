
using Contract.Dtos.UsersDtos.ReadDtos;
using Contract.Dtos.UsersDtos.WriteDtos;
using Contract.Dtos.WaletDtos.WriteDtos;
using Contract.Users;
using Contract.Wallets;
using System.ComponentModel.DataAnnotations;

namespace Application.Users;

public class UserService : IUserService
{
    private readonly IUserRepo _UserRepo;
    private readonly IWalletRepo _WalletRepo;

    public UserService(IUserRepo UserRepo,IWalletRepo WalletRepo)
    {
        _UserRepo = UserRepo;
        _WalletRepo = WalletRepo;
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
       var UserId= await _UserRepo.Add(UserWrite);
        var WalletWrite = new WalletWriteDto(UserId, Convert.ToDecimal(0));
        await _WalletRepo.AddWallet(WalletWrite);
    }

    public async Task SingOut(Guid UserId)
    {
       await _UserRepo.Remove(UserId);
    }
}
