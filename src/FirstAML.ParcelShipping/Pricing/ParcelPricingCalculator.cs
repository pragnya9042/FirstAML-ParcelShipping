using System;
using System.Collections.Generic;
using System.Linq;

namespace FirstAML.ParcelShipping.Pricing;

/// <summary>
/// Prices a single parcel by asking every configured rule whether it applies,
/// and selecting the cheapest applicable result.
/// </summary>
public sealed class ParcelPricingCalculator
{
    private readonly IReadOnlyList<IParcelPricingRule> _rules;

    public ParcelPricingCalculator(IEnumerable<IParcelPricingRule> rules)
    {
        if (rules is null) throw new ArgumentNullException(nameof(rules));

        _rules = rules.ToList();
        if (_rules.Count == 0)
            throw new ArgumentException("At least one pricing rule is required.", nameof(rules));
    }

    public ParcelPriceResult PriceParcel(Parcel parcel)
    {
        if (parcel is null) throw new ArgumentNullException(nameof(parcel));

        var applicableResults = _rules
            .Where(rule => rule.CanPrice(parcel))
            .Select(rule => new ParcelPriceResult(rule.ParcelType, rule.CalculateCost(parcel)))
            .ToList();

        if (applicableResults.Count == 0)
        {
            throw new InvalidOperationException(
                $"No pricing rule could price a parcel with dimensions " +
                $"{parcel.Length}x{parcel.Width}x{parcel.Height}cm.");
        }

        return applicableResults.OrderBy(result => result.Cost).First();
    }
}
