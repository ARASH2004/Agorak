using Contract.Dtos.ShareDtos.WriteDtos;
using Contract.Houses;
using Contract.Shares;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UserPresentation.API.Dtos.ShareDtos.RequestDtos;
using UserPresentation.API.Dtos.ShareDtos.ResponseDtos;

namespace UserPresentation.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ShareController: ControllerBase
    {
        private readonly IShareService _ShareService;
        private readonly IHousService housService;

        public ShareController(IShareService ShareService,IHousService HousService)
        {
            _ShareService = ShareService;
            housService = HousService;
        }
        [HttpPost]
        public async Task<ActionResult> BuyShare([FromBody] BuyShareRequestDto Request)
        {
            try
            {
                var BuyShareWrite = new BuyShareWriteDto(Request.UserId, Request.HousId, Request.Count);
               await _ShareService.BuyShare(BuyShareWrite);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut]
        public async Task<ActionResult> SetShareForSell([FromBody] SetForSellRequestDto Request)
        {
            try
            {
                var SetForSellWrite = new SetForSellWriteDto(Request.ShareId, Request.SellPrice);
                await _ShareService.SetForSale(SetForSellWrite);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut]
        public async Task<ActionResult> Sell([FromBody] SellShareRequestDto Request)
        {
            try
            {
                var SellWrite = new SellShareWriteDto(Request.ShareId, Request.UserId, Request.SellPrice);
                await _ShareService.SellShare(SellWrite);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public async Task<ActionResult<List<ShareResponseDto>>> GetUsersShare(Guid UserId, int PageSize, int Page)
        {
            try
            {
                var Shares = await _ShareService.GetUserShares(UserId, PageSize, Page);
                var userShares = Shares.Select(s => new ShareResponseDto(s.Id, s.UserId, s.HousId, s.BuyedPrice)).ToList(); 
                return Ok(userShares);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
