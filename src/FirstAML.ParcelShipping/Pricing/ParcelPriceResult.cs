namespace FirstAML.ParcelShipping.Pricing;

/// <summary>
/// The priced outcome for a single parcel: which category it was priced as, and its cost.
/// </summary>
public sealed record ParcelPriceResult(string ParcelType, decimal Cost);
