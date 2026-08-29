using System.Collections.Generic;
using FirstAML.ParcelShipping.Pricing;

namespace FirstAML.ParcelShipping;

/// <summary>
/// The result of pricing an order: each parcel's individual cost, any
/// additional order-level charges (e.g. speedy shipping), and the order total.
/// </summary>
public sealed record ShippingQuote(
    IReadOnlyList<ParcelPriceResult> ParcelCosts,
    IReadOnlyList<ShippingCharge> AdditionalCharges,
    decimal TotalCost);
