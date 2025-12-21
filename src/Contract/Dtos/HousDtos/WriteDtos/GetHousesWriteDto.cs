

using Domain.Houses.Enums;

namespace Contract.Dtos.HousDtos.WriteDtos;

public record GetHousesWriteDto(HousStatus Status,int PageSize, int Page);

