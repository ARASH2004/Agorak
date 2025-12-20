
namespace Contract.Dtos.ShareDtos.WriteDtos;

public record SellShareRequestDto(Guid ShareId, Guid UserId,decimal SellPrice);

