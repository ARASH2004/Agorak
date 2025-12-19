
using Contract.Dtos.HousDtos.ReadDtos;
using Contract.Dtos.HousDtos.WriteDtos;
using Contract.Dtos.ShareDtos.ReadDtos;

namespace Contract.Hauses
{
    public interface IHouseRepo
    {
        Task Add(HousWriteDto HousWrite);
        Task Remove(Guid HousId);
        Task UpdatePrice(UpdatePriceWriteDto UpdatePriceWrite);
        Task ReduceAvailableShare(ReduceAvailableShareWriteDto ReduceShareWrite);
        Task<HousReadDto> UpdateStatus(HousStatusWriteDto HousStatusWrite);
        Task<AvailableShareReadDto> GetHousAvailableShare(Guid HousId);
    }
}
