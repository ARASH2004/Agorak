
using Contract.Dtos.ShareDtos.ReadDtos;
using Contract.Dtos.ShareDtos.WriteDtos;

namespace Contract.Shares;

public interface IShareService
{
    Task BuyShare(BuyShareWriteDto BuyShareWrite);
    Task SetForSale(SetForSellWriteDto setForSellWrite);
    Task SellShare(SellShareWriteDto SellShareWrite);
    Task<List<ShareReadDto>> GetUserShares(Guid UserId, int PageSize, int Page);
}

