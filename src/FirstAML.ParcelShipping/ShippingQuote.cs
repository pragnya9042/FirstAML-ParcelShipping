using System.Collections.Generic;
using FirstAML.ParcelShipping.Pricing;

namespace FirstAML.ParcelShipping;

/// <summary>
/// The result of pricing an order: each parcel's individual cost, and the order total.
/// </summary>
public sealed record ShippingQuote(IReadOnlyList<ParcelPriceResult> ParcelCosts, decimal TotalCost);
