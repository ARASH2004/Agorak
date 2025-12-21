using Contract.Dtos.HousDtos.ReadDtos;
using Contract.Dtos.HousDtos.WriteDtos;
using Contract.Dtos.ShareDtos.ReadDtos;
using Contract.Dtos.UsersDtos.ReadDtos;
using Contract.Houses;
using Contract.Users;
using Domain.Houses;

namespace Application.Houses
{
    public class HousService : IHousService
    {
        private readonly IHouseRepo _HouseRepo;
        private readonly IUserRepo _UserRepo;

        public HousService(IHouseRepo HouseRepo,IUserRepo UserRepo)
        {
            _HouseRepo = HouseRepo;
            _UserRepo = UserRepo;
        }
        public async Task<HousReadDto> Add(HousWriteDto HousWrite)
        {
           return await _HouseRepo.Add(HousWrite);
        }

        public async Task ChangeHousStatus(HousStatusWriteDto HousStatusWrite)
        {
            await _HouseRepo.UpdateStatus(HousStatusWrite);
        }

        public async Task ChangePrice(UpdatePriceWriteDto PriceWrite)
        {
            try
            {
                await _HouseRepo.UpdatePrice(PriceWrite);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        public async Task<List<HousReadDto>> GetHouses(GetHousesWriteDto GetHousesWrite)
        {
            try
            {
              var Houses =  await _HouseRepo.GetHouses(GetHousesWrite);
              return Houses;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        public async Task<List<UserReadDto>> GetUsersOfHous(Guid HousId, int PageSize, int Page)
        {
            try
            {
                var Users =  await _UserRepo.GetUsersOfHous(HousId, PageSize, Page);
                return Users.ToList();   
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        public async Task Remove(Guid HousId)
        {
            try
            {
                await _HouseRepo.Remove(HousId);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

       

      
    }
}
