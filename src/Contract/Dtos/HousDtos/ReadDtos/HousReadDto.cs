
using Domain.Houses.Enums;

namespace Contract.Dtos.HousDtos.ReadDtos;

public record HousReadDto(Guid Id,string Name, List<decimal> Price,decimal PricePerBrick,int TotalShare, string Location, int AvailableShares,
                            HousStatus Status, string City, string Region);

