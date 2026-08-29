namespace FirstAML.ParcelShipping;

/// <summary>
/// A named cost adjustment shown as its own line item in the order output,
/// separate from individual parcel costs (e.g. a speedy shipping surcharge).
/// </summary>
/// <remarks>
/// Kept generic rather than named specifically for speedy shipping, because
/// the brief describes both surcharges and discounts the same way: "listed
/// as a separate item in the output, with its associated cost/saving."
/// A positive amount is a surcharge; a future discount would use a negative
/// amount, e.g. "-$2".
/// </remarks>
public sealed record ShippingCharge(string Name, decimal Amount);
