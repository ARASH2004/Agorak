namespace UserPresentation.API.Dtos.ShareDtos.RequestDtos;

public record BuyShareRequestDto(Guid UserId,Guid HousId,int Count);
