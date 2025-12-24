using Contract.Dtos.WaletDtos.WriteDtos;
using Contract.Wallets;
using Domain.Wallets.Enum;
using Microsoft.AspNetCore.Mvc;
using Parbad;
using Parbad.AspNetCore;
using Parbad.Gateway.ParbadVirtual;
using UserPresentation.API.Dtos.WaletDtos.WriteDtos;

namespace UserPresentation.API.Controllers;
[ApiController]
[Route("[controller]/[action]")]
public class PaymentController : ControllerBase
{
    private readonly IWalletService _WalletService;
    private readonly IOnlinePayment _OnlinePayment;

    public PaymentController(IWalletService walletService, IOnlinePayment onlinePayment)
    {
        _WalletService = walletService;
        _OnlinePayment = onlinePayment;
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] ChargeWalletRequestDto request)
    {
        var trackingNumber = long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss"));
        var callbackUrl = Url.Action("Verify", "Payment", null, Request.Scheme);

        var req = await _OnlinePayment.RequestAsync(invoice => invoice
            .UseParbadVirtual()
            .SetTrackingNumber(trackingNumber)
            .SetCallbackUrl(callbackUrl)
            .SetAmount(request.Amount));

        await _WalletService.CreatePayment(new PaymentWriteDto(
            request.WalletId,
            req.GatewayName,
            trackingNumber,
            request.Amount, 
            "Charge Wallet"));

        if (req.IsSucceed)
            return req.GatewayTransporter.TransportToGateway();  // returns HTML auto-submit form

        return BadRequest(new { message = "Payment request failed" });
    }

    [HttpPost("verify")]
    public async Task<IActionResult> Verify()
    {
        var invoice = await _OnlinePayment.FetchAsync();
        var result = await _OnlinePayment.VerifyAsync(invoice);

        if (result.IsSucceed)
        {
            var payment = await _WalletService.GetPaymentByTrackingNumber(result.TrackingNumber);
            await _WalletService.CompletePayment(new TransactionWriteDto(
                payment.walletId,
                payment.TrackingNumber, 
                payment.amount,
                TransactionType.Deposit,
                payment.PaymentId));

            return Ok(new { message = "Payment successful" });
        }

        return BadRequest(new { message = "Payment verification failed" });
    }
}

