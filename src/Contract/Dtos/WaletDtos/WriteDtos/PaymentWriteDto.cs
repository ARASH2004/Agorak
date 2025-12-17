
namespace Contract.Dtos.WaletDtos.WriteDtos;

public record PaymentWriteDto(Guid walletId, string GatewayAuthority, long TrackingNumber, decimal amount, string description = null);

