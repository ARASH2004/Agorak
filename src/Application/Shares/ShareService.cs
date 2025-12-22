
using Contract.Dtos.HousDtos.WriteDtos;
using Contract.Dtos.ShareDtos.ReadDtos;
using Contract.Dtos.ShareDtos.WriteDtos;
using Contract.Houses;
using Contract.Shares;

namespace Application.Shares;

public class ShareService : IShareService
{
    private readonly IshareRepo _ShareRepo;
    private readonly IHouseRepo _HouseRepo;

    public ShareService(IshareRepo ShareRepo,IHouseRepo HouseRepo)
    {
        _ShareRepo = ShareRepo;
        _HouseRepo = HouseRepo;
    }
    public async Task BuyShare(BuyShareWriteDto BuyShareWrite)
    {
        try
        {
            var AvailableShares = await _HouseRepo.GetHousAvailableShare(BuyShareWrite.HousId);
            if (BuyShareWrite.Count > AvailableShares.AvailableCount)
            {
                throw new ArgumentOutOfRangeException($"We Only Have {AvailableShares} Share");
            }
             for(int Count = 1; Count <= BuyShareWrite.Count; Count++)
            {

                var Share = new ShareWriteDto(BuyShareWrite.UserId, BuyShareWrite.HousId, AvailableShares.Price);
                await _ShareRepo.Add(Share);
            }
            var ReduceAavailableShareWrite = new ReduceAvailableShareWriteDto(BuyShareWrite.HousId, BuyShareWrite.Count);

            await _HouseRepo.ReduceAvailableShare(ReduceAavailableShareWrite);
        }
        catch (Exception ex) 
        {
            throw new ArgumentOutOfRangeException(ex.Message);
        }
        
    }

    public async Task<List<ShareReadDto>> GetUserShares(Guid UserId, int PageSize, int Page)
    {
        try
        {
            var UserShares = await _ShareRepo.GetUserShares(UserId, PageSize, Page);
            return UserShares;        
        }
        catch(Exception ex)
        {
            throw new ArgumentOutOfRangeException(ex.Message);
        }
    }

    public async Task SellShare(SellShareWriteDto SellShareWrite)
    {
        try
        {
             await _ShareRepo.SellShare(SellShareWrite);
        }
        catch(Exception ex)
        {
            throw new ArgumentOutOfRangeException(ex.Message);
        }
    }

    public async Task SetForSale(SetForSellWriteDto setForSellWrite)
    {
        try
        {
           await _ShareRepo.SetForSell(setForSellWrite);
        }
        catch(Exception ex)
        {
            throw new ArgumentOutOfRangeException(ex.Message);
        }
    }
}
