
using Domain.Houses.Enums;

namespace Contract.Dtos.HousDtos.WriteDtos;

public record HousWriteDto(string Name, decimal Price, string Location, int AvailableShares, HousStatus Status, string City, string Region);

