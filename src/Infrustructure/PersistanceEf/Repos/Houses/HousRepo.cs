
using Contract.Dtos.HousDtos.ReadDtos;
using Contract.Dtos.HousDtos.WriteDtos;
using Contract.Dtos.ShareDtos.ReadDtos;
using Contract.Houses;
using Domain.Houses;
using Microsoft.EntityFrameworkCore;

namespace Infrustructure.PersistanceEf.Repos.Houses;

public class HousRepo : IHouseRepo
{
    private readonly AppDbContext _Db;

    public HousRepo(AppDbContext Db)
    {
        _Db = Db;
    }
    public async Task<HousReadDto> Add(HousWriteDto HousWrite)
    {
        var House = new Hous(HousWrite.Name,
            HousWrite.Price,
            HousWrite.Location,
            HousWrite.AvailableShares,
            HousWrite.Status,
            HousWrite.City,
            HousWrite.Region);
        _Db.Houses.Add(House);
       await _Db.SaveChangesAsync();
        return new HousReadDto(House.Id,
             House.Name,
             House.Prices.ToList(),
             House.GetPricePerBrick(),
             House.GetTotalShares(),
             House.Location,
             House.AvailableShares,
             House.Status,
             House.City,
             House.Region);
    }

    public async Task<AvailableShareReadDto> GetHousAvailableShare(Guid HousId)
    {
        var availableShare = await _Db.Houses.Where(h => h.Id == HousId && h.IsDeleted == false)
            .Select(h=>new AvailableShareReadDto(h.AvailableShares,h.Prices.Last())).FirstOrDefaultAsync();
        if (availableShare.AvailableCount < 0 ) 
        {
            throw new ArgumentNullException(nameof(HousId), "House doesn't exist Or It Doesnt Have Enugh Available Share");
        }
        return availableShare;
    }

    public async Task<List<HousReadDto>> GetHouses(GetHousesWriteDto GetHousesWrite)
    {
        var Houses = await _Db.Houses.Include(h => h.Shares).Where(h=>h.Status== GetHousesWrite.Status && h.IsDeleted == false)
          .Select(h=> new HousReadDto(h.Id,
            h.Name,
            h.Prices.ToList(),
            h.GetPricePerBrick(),
            h.GetTotalShares(),
            h.Location,
            h.AvailableShares,
            h.Status,
            h.City,
            h.Region)).ToListAsync();
        if (Houses == null)
            throw new ArgumentNullException("House not found");

        return Houses;
    }

    public async Task ReduceAvailableShare(ReduceAvailableShareWriteDto ReduceShareWrite)
    {
        var house = await _Db.Houses.FirstOrDefaultAsync(h => h.Id == ReduceShareWrite.HousId);
        if (house == null)
            throw new ArgumentNullException("House not found"); 
        house.ReduceAvailableSHare(ReduceShareWrite.ReduceCount);
        _Db.Houses.Update(house);
        await _Db.SaveChangesAsync();
    }

    public async Task Remove(Guid HousId)
    {
        var house = await _Db.Houses.FirstOrDefaultAsync(h => h.Id == HousId);
        if (house == null)
            throw new ArgumentNullException("House not found");
        house.Remove();
        _Db.Houses.Update(house);
        await _Db.SaveChangesAsync();

    }

    public async Task UpdatePrice(UpdatePriceWriteDto UpdatePriceWrite)
    {
        var house = await _Db.Houses.FirstOrDefaultAsync(h => h.Id == UpdatePriceWrite.HousId);
        if (house == null)
            throw new ArgumentNullException("House not found");
        house.UpdatePrice(UpdatePriceWrite.Price);
        _Db.Houses.Update(house);
        await _Db.SaveChangesAsync();
    }

    public async Task<HousReadDto> UpdateStatus(HousStatusWriteDto HousStatusWrite)
    {
        var House = await _Db.Houses.Include(h=>h.Shares).FirstOrDefaultAsync(h => h.Id == HousStatusWrite.HousId && h.IsDeleted == false);
        if (House == null)
            throw new ArgumentNullException("House not found");
        decimal HousPricePerBrick = House.GetPricePerBrick();
        int TotalShare = House.GetTotalShares();
        House.UpdateStatus(HousStatusWrite.housStatus);
        _Db.Houses.Update(House);
        await _Db.SaveChangesAsync();
        return new HousReadDto(House.Id, 
            House.Name,
            House.Prices.ToList(),
            HousPricePerBrick,
            TotalShare,
            House.Location,
            House.AvailableShares, 
            House.Status, House.City, 
            House.Region);
    }
}
