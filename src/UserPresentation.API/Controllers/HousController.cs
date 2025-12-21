using Contract.Dtos.HousDtos.WriteDtos;
using Contract.Houses;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UserPresentation.API.Dtos.HousDtos.RequestDtos;
using UserPresentation.API.Dtos.HousDtos.ResponseDtos;

namespace UserPresentation.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class HousController : ControllerBase
{
    private readonly IHousService _HousService;

    public HousController(IHousService HousService)
    {
        _HousService = HousService;
    }
    [HttpPost]
    public async Task<ActionResult<HousResponseDto>> AddHous([FromBody] HousAddRequestDto Request)
    {
        var HousWrite = new HousWriteDto(
            Request.Name,
            Request.Price,
            Request.Location, 
            Request.AvailableShares,
            Request.Status,
            Request.City,
            Request.Region);
        var Hous= await _HousService.Add(HousWrite);
        return Ok(new HousResponseDto(Hous.Id,
            Hous.Name, 
            Hous.Price, 
            Hous.PricePerBrick,Hous.TotalShare,
            Hous.Location,
            Hous.AvailableShares,
            Hous.Status,
            Hous.City, 
            Hous.Region));
    }
    [HttpPatch]
    public async Task<ActionResult> UpdateHousStatus(HousStatusUpdateRequestDto Request)
    {
        try
        {
            var UpdateStatus = new HousStatusWriteDto(Request.HousId, Request.housStatus);
            await _HousService.ChangeHousStatus(UpdateStatus);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPut]
    public async Task<ActionResult> UpdateHousPrice(UpdateHousPriceRequestDto Request)
    {
        try
        {
            var UpdateStatus = new UpdatePriceWriteDto(Request.HousId, Request.Price);
            await _HousService.ChangePrice(UpdateStatus);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
   
    [HttpDelete("{HousId}")]
    public async Task<ActionResult> RemoveHous(Guid HousId)
    {
        try
        {
            await _HousService.Remove(HousId);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<ActionResult<HousResponseDto>> GetHouses([FromBody] GetHousesRequestDto Request)
    {
        try
        {
            var Filters = new GetHousesWriteDto(Request.HousStatus, Request.PageSize, Request.Page);
            var Houses = await _HousService.GetHouses(Filters);
            return Ok(Houses.Select(h=>new HousResponseDto(
                h.Id,
                h.Name,
                h.Price.ToList(),
                h.PricePerBrick,
                h.TotalShare,
                h.Location,
                h.AvailableShares,
                h.Status,
                h.City,
                h.Region)));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
