namespace Torq.Application.Features.Orders.Dtos;

/// <summary>Shipping address captured as an immutable snapshot on checkout.</summary>
public sealed record ShippingAddressDto(
    string RecipientName,
    string Phone,
    string City,
    string StreetAddress,
    string PostalCode);
