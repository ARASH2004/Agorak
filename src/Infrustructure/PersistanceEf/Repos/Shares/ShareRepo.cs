
using Azure;
using Contract.Dtos.ShareDtos.ReadDtos;
using Contract.Dtos.ShareDtos.WriteDtos;
using Contract.Shares;
using Domain.Shares;
using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrustructure.PersistanceEf.Repos.Shares;

public class ShareRepo : IshareRepo
{
    private readonly AppDbContext _Db;

    public ShareRepo(AppDbContext Db)
    {
        _Db = Db;
    }
    public async Task Add(ShareWriteDto ShareWrite)
    {
        var Share = new Share(ShareWrite.UserId, ShareWrite.HousId, ShareWrite.BuyedPrice);
        _Db.Shares.Add(Share);
        await _Db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ShareReadDto>> GetUserShares(Guid UserId, int PageSize, int Page)
    {
        var Shares = await _Db.Shares
     .Where(s => s.UserId == UserId)
     .Skip((Page - 1) * PageSize)
     .Take(PageSize)
     .Select(s => new ShareReadDto(
         s.Id,
         s.UserId,
         s.HousId,
         s.BuyedPrice
     ))
     .ToListAsync();

        return Shares;
    }


    public async Task SellShare(SellShareWriteDto SellShareWrite)
    {
        try
        {
            var Share = await _Db.Shares.FirstOrDefaultAsync(s => s.Id == SellShareWrite.ShareId);
            if (Share == null)
            {
                throw new ArgumentNullException("User Doesnt Have Any Share");
            }
            Share.SellShare(SellShareWrite.UserId, SellShareWrite.SellPrice);
            _Db.Shares.Update(Share);
            await _Db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new ArgumentException("this share isnt available for sell");
        }
    }

    public async Task SetForSell(SetForSellWriteDto SetForSellWrite)
    {
        var Share = await _Db.Shares.FirstOrDefaultAsync(s => s.Id == SetForSellWrite.ShareId);
        if (Share == null)
        {
            throw new ArgumentNullException("User Doesnt Have Any Share");
        }
        Share.SetForSell(SetForSellWrite.SellPrice);
        _Db.Shares.Update(Share);
        await _Db.SaveChangesAsync();
    }
}
