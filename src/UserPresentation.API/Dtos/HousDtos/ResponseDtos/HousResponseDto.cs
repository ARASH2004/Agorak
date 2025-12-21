using Domain.Houses.Enums;

namespace UserPresentation.API.Dtos.HousDtos.ResponseDtos;

public record HousResponseDto(Guid Id, string Name, List<decimal> Price, decimal PricePerBrick, int TotalShare, string Location, int AvailableShares,
                            HousStatus Status, string City, string Region);

