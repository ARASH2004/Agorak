
using Domain.Houses.Enums;

namespace Contract.Dtos.HousDtos.WriteDtos;

public record HousAddRequestDto(string Name, decimal Price, string Location, int AvailableShares, HousStatus Status, string City, string Region);

