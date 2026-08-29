using System;
using System.Collections.Generic;
using System.Linq;
using FirstAML.ParcelShipping.Pricing;

namespace FirstAML.ParcelShipping;

/// <summary>
/// Calculates the cost of shipping an order of parcels. This is the main
/// entry point consumers of the library should use.
/// </summary>
public sealed class ShippingOrderCalculator
{
    private readonly ParcelPricingCalculator _pricingCalculator;

    /// <summary>Creates a calculator using the courier's current standard pricing rules.</summary>
    public ShippingOrderCalculator() : this(new ParcelPricingCalculator(DefaultPricingRules.Create()))
    {
    }

    /// <summary>Creates a calculator using a custom pricing calculator (primarily for testing).</summary>
    public ShippingOrderCalculator(ParcelPricingCalculator pricingCalculator)
    {
        _pricingCalculator = pricingCalculator ?? throw new ArgumentNullException(nameof(pricingCalculator));
    }

    /// <summary>
    /// Calculates the cost of shipping every parcel in the order, and the order total.
    /// </summary>
    public ShippingQuote CalculateCost(IEnumerable<Parcel> parcels)
    {
        if (parcels is null) throw new ArgumentNullException(nameof(parcels));

        var parcelList = parcels.ToList();
        if (parcelList.Count == 0)
            throw new ArgumentException("An order must contain at least one parcel.", nameof(parcels));

        var parcelCosts = parcelList.Select(_pricingCalculator.PriceParcel).ToList();
        var totalCost = parcelCosts.Sum(result => result.Cost);

        return new ShippingQuote(parcelCosts, totalCost);
    }
}
