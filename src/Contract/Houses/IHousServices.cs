
using Contract.Dtos.HousDtos.WriteDtos;
using Domain.Houses;

namespace Contract.Houses;

public interface IHousServices
{
    Task<Hous> Add(HousWriteDto HousWrite);
    Task ChangeHousStatus(HousStatusWriteDto HousStatusWrite);
    Task Remove(Guid HousId);
    Task ChangePrice(UpdatePriceWriteDto PriceWrite);
}
