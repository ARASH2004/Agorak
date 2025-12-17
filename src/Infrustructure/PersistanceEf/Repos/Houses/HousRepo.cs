
using Contract.Dtos.HousDtos.ReadDtos;
using Contract.Dtos.HousDtos.WriteDtos;
using Contract.Hauses;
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
    public async Task Add(HousWriteDto HousWrite)
    {
        var Hous = new Hous(HousWrite.Name, HousWrite.Price, HousWrite.Location, HousWrite.AvailableShares, HousWrite.Status,
            HousWrite.City, HousWrite.Region);
       _Db.Houses.Add(Hous);
       await _Db.SaveChangesAsync();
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
        var house = await _Db.Houses.FirstOrDefaultAsync(h => h.Id == HousStatusWrite.HousId);
        if (house == null)
            throw new ArgumentNullException("House not found");
        house.UpdateStatus(HousStatusWrite.housStatus);
        _Db.Houses.Update(house);
        await _Db.SaveChangesAsync();
        return new HousReadDto(house.Id, house.Name, house.Prices.ToList(), house.Location,
            house.AvailableShares, house.Status, house.City, house.Region);
    }
}
