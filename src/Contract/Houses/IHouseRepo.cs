using Contract.Dtos.HousDtos.ReadDtos;
using Contract.Dtos.HousDtos.WriteDtos;
using Contract.Dtos.ShareDtos.ReadDtos;

namespace Contract.Houses
{
    public interface IHouseRepo
    {
        Task<HousReadDto> Add(HousWriteDto HousWrite);
        Task Remove(Guid HousId);
        Task UpdatePrice(UpdatePriceWriteDto UpdatePriceWrite);
        Task ReduceAvailableShare(ReduceAvailableShareWriteDto ReduceShareWrite);
        Task<HousReadDto> UpdateStatus(HousStatusWriteDto HousStatusWrite);
        Task<AvailableShareReadDto> GetHousAvailableShare(Guid HousId);
        Task<List<HousReadDto>> GetHouses(GetHousesWriteDto GetHousesWrite);
    }
}
