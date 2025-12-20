using Domain.Houses.Enums;

namespace UserPresentation.API.Dtos.HousDtos.RequestDtos;

public record HousAddRequestDto(string Name, decimal Price, string Location, int AvailableShares, HousStatus Status, string City, string Region);

