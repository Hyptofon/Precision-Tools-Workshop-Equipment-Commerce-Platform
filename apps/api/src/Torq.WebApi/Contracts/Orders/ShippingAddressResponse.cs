namespace Torq.WebApi.Contracts.Orders;

/// <summary>Shipping address snapshot returned on order details.</summary>
public sealed record ShippingAddressResponse(
    string RecipientName,
    string Phone,
    string City,
    string StreetAddress,
    string PostalCode);
