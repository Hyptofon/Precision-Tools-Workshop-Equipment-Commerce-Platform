namespace Torq.WebApi.Contracts.Orders;

/// <summary>Shipping address payload submitted during checkout.</summary>
/// <param name="RecipientName">Full name of the recipient.</param>
/// <param name="Phone">Contact phone number.</param>
/// <param name="City">Destination city.</param>
/// <param name="StreetAddress">Street, building, and apartment.</param>
/// <param name="PostalCode">Postal or ZIP code.</param>
public sealed record ShippingAddressRequest(
    string RecipientName,
    string Phone,
    string City,
    string StreetAddress,
    string PostalCode);
