
using Contract.Dtos.HousDtos.WriteDtos;
using Contract.Dtos.ShareDtos.ReadDtos;
using Contract.Dtos.ShareDtos.WriteDtos;
using Contract.Dtos.WaletDtos.WriteDtos;
using Contract.Houses;
using Contract.Shares;
using Contract.Wallets;

namespace Application.Shares;

public class ShareService : IShareService
{
    private readonly IshareRepo _ShareRepo;
    private readonly IHouseRepo _HouseRepo;
    private readonly IWalletRepo _WalletRepo;

    public ShareService(IshareRepo ShareRepo,IHouseRepo HouseRepo,IWalletRepo WalletRepo)
    {
        _ShareRepo = ShareRepo;
        _HouseRepo = HouseRepo;
        _WalletRepo = WalletRepo;
    }
    public async Task BuyShare(BuyShareWriteDto BuyShareWrite)
    {
        try
        {

            var AvailableShares = await _HouseRepo.GetHousAvailableShare(BuyShareWrite.HousId);
            var UserWallet = await _WalletRepo.GetUserWallet(BuyShareWrite.UserId);
            var TotalPrice = AvailableShares.Price * BuyShareWrite.Count;
            var WithdrowWrite = new WithdrowWalletWriteDto(UserWallet.WalletId, TotalPrice);
            if(BuyShareWrite.Count <= 0)
            {
                throw new ArgumentOutOfRangeException("select 1 or more");
            }
            if (AvailableShares.AvailableCount < BuyShareWrite.Count)
            {
                throw new ArgumentOutOfRangeException($"We Only Have {AvailableShares} Share");
            }
            if ( TotalPrice > UserWallet.Balance)
            {
                throw new ArgumentOutOfRangeException("your Wallet Balence Isnt Enough");
            }
                for (int Count =1; Count <= BuyShareWrite.Count; Count++)
            {

                var Share = new ShareWriteDto(BuyShareWrite.UserId, BuyShareWrite.HousId, AvailableShares.Price);
                await _ShareRepo.Add(Share);
            }
            var ReduceAavailableShareWrite = new ReduceAvailableShareWriteDto(BuyShareWrite.HousId, BuyShareWrite.Count);

            await _HouseRepo.ReduceAvailableShare(ReduceAavailableShareWrite);
            await _WalletRepo.WithdrowWallet(WithdrowWrite);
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
