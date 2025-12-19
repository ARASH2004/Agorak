using Contract.Dtos.UsersDtos.WriteDtos;
using Contract.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Houses
{
    public class UsersServices : IUserService
    {
        private readonly IUserRepo _UserRepo;

        public UsersServices(IUserRepo UserRepo)
        {
            _UserRepo = UserRepo;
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
}
