namespace Contract.Dtos.WaletDtos.ReadDtos;

public record PaymentReadDto(Guid PaymentId,Guid walletId, string GatewayAuthority, long TrackingNumber, decimal amount, string description = null);

