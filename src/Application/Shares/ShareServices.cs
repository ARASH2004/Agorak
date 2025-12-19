
using Contract.Dtos.ShareDtos.WriteDtos;
using Contract.Hauses;
using Contract.Shares;

namespace Application.Shares;

public class ShareServices : IShareService
{
    private readonly IshareRepo _ShareRepo;
    private readonly IHouseRepo _HouseRepo;

    public ShareServices(IshareRepo ShareRepo,IHouseRepo HouseRepo)
    {
        _ShareRepo = ShareRepo;
        _HouseRepo = HouseRepo;
    }
    public async Task BuyShare(BuyShareWriteDto BuyShareWrite)
    {
        try
        {
            var AvailableShares = await _HouseRepo.GetHousAvailableShare(BuyShareWrite.HousId);
            if (AvailableShares.AvailableCount < BuyShareWrite.Count)
            {
                throw new ArgumentOutOfRangeException($"We Only Have {AvailableShares} Share");
            }
             for(int Count = 0; Count <= BuyShareWrite.Count; Count++)
            {

                var Share = new ShareWriteDto(BuyShareWrite.UserId, BuyShareWrite.HousId, AvailableShares.Price);
                await _ShareRepo.Add(Share);
            }
        }
        catch (Exception ex) 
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
