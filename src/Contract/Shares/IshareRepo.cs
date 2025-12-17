using Contract.Dtos.ShareDtos.ReadDtos;
using Contract.Dtos.ShareDtos.WriteDtos;
using Domain.Shares;
namespace Contract.Shares;

public interface IshareRepo
{
    Task Add(ShareWriteDto ShareWrite);
    Task SetForSell(SetForSellWriteDto SetForSellWrite);
    Task SellShare(SellShareWriteDto SellShareWrite);
    Task<IReadOnlyList<ShareReadDto>> GetUserShares(Guid UserId, int PageSize, int Page);
}
