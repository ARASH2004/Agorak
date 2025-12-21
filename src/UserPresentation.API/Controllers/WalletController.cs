using Contract.Dtos.WaletDtos.WriteDtos;
using Contract.Wallets;
using Domain.Wallets.Enum;
using Microsoft.AspNetCore.Mvc;
using Parbad;
using Parbad.AspNetCore;
using Parbad.Gateway.ParbadVirtual;
using System.Threading.Tasks;
using UserPresentation.API.Dtos.WaletDtos.ResponseDtos;
using UserPresentation.API.Dtos.WaletDtos.WriteDtos;

namespace UserPresentation.API.Controllers;
[ApiController]
[Route("[controller]/[action]")]
public class WalletController : ControllerBase
{
    private readonly IWalletService _WalletService;
    private readonly IOnlinePayment _OnlinePayment;

    public WalletController(IWalletService WalletService,IOnlinePayment OnlinePayment)
    {
        _WalletService = WalletService;
        _OnlinePayment = OnlinePayment;
    }
    [HttpGet("{UserId}")]
    public async Task<ActionResult<WalletResponseDto>> GetUserWallet(Guid UserId)
    {
        try
        {
            var UserWallet = await _WalletService.GetUserWallet(UserId);
            return Ok(new WalletResponseDto(UserWallet.WalletId,
                UserWallet.UserId,
                UserWallet.Balance,
                UserWallet.Transactions.ToList()));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPost]
    public async Task<IActionResult> Deposit([FromBody] ChargeWalletRequestDto request)
    {
        var trackingNumberString = DateTime.Now.ToString("yyyyMMddHHmmss"); 
        var trackingNumber = long.Parse(trackingNumberString);
        var callbackUrl = Url.Action( action: "Verify", controller: "Wallet", values: null, protocol: Request.Scheme );
        var req = await _OnlinePayment.RequestAsync(invoice => invoice .UseParbadVirtual()
        .SetTrackingNumber(trackingNumber)
        .SetCallbackUrl(callbackUrl)
        .SetAmount(request.Amount));
        var PaymentWrite = new PaymentWriteDto(
            walletId: request.WalletId,
            GatewayAuthority: req.GatewayName,
            TrackingNumber: trackingNumber,
            amount: request.Amount,
            description: "Charge Wallet"
            );
         await _WalletService.CreatePayment(PaymentWrite);
         if (req.IsSucceed)
         {
            return  req.GatewayTransporter.TransportToGateway();
        }
         else
         {
             return BadRequest("Payment request failed.");
        }
    }
    [HttpPost]
    public async Task<IActionResult> Verify()
    {
        var Invoice = await _OnlinePayment.FetchAsync();
        var result = await  _OnlinePayment.VerifyAsync(Invoice);
        if (result.IsSucceed)
        {
            var Payment = await _WalletService.GetPaymentByTrackingNumber(result.TrackingNumber);
            var TransactionWrite = new TransactionWriteDto(
                Payment.walletId,
                Payment.TrackingNumber,
                Payment.amount,
                TransactionType.Deposit,
                Payment.PaymentId
                );
            await _WalletService.CompletePayment(TransactionWrite);
            return Ok("Payment successful.");
        }
        else
        {
            return BadRequest("Payment verification failed.");
        }
    }
}
