
using Domain.Houses.Enums;

namespace Contract.Dtos.HousDtos.ReadDtos;

public record HousResponseDto(Guid Id,string Name, List<decimal> Price, string Location, int AvailableShares,
                            HousStatus Status, string City, string Region);

