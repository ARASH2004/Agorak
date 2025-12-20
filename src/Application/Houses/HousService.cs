using Contract.Dtos.HousDtos.ReadDtos;
using Contract.Dtos.HousDtos.WriteDtos;
using Contract.Dtos.ShareDtos.ReadDtos;
using Contract.Hauses;
using Contract.Houses;
using Domain.Houses;

namespace Application.Houses
{
    public class HousService : IHousService
    {
        public Task<Hous> Add(HousWriteDto HousWrite)
        {
            throw new NotImplementedException();
        }

        public Task ChangeHousStatus(HousStatusWriteDto HousStatusWrite)
        {
            throw new NotImplementedException();
        }

        public Task ChangePrice(UpdatePriceWriteDto PriceWrite)
        {
            throw new NotImplementedException();
        }

        public Task Remove(Guid HousId)
        {
            throw new NotImplementedException();
        }
    }
}
