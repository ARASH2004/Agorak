
using Contract.Dtos.HousDtos.ReadDtos;
using Contract.Dtos.HousDtos.WriteDtos;
using Contract.Dtos.UsersDtos.ReadDtos;
using Domain.Houses;

namespace Contract.Houses;

public interface IHousService
{
    Task<HousReadDto> Add(HousWriteDto HousWrite);
    Task ChangeHousStatus(HousStatusWriteDto HousStatusWrite);
    Task Remove(Guid HousId);
    Task ChangePrice(UpdatePriceWriteDto PriceWrite);
    Task<List<UserReadDto>> GetUsersOfHous(Guid HousId, int PageSize, int Page);
    Task<List<HousReadDto>> GetHouses(GetHousesWriteDto GetHousesWrite);
}
