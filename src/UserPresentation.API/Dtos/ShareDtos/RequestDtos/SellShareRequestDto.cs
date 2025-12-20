namespace UserPresentation.API.Dtos.ShareDtos.RequestDtos;

public record SellShareRequestDto(Guid ShareId, Guid UserId,decimal SellPrice);

