using System.Collections.Generic;
using FirstAML.ParcelShipping.Pricing.Rules;

namespace FirstAML.ParcelShipping.Pricing;

/// <summary>
/// The standard set of pricing rules currently in effect for the courier's parcel sizes.
/// </summary>
public static class DefaultPricingRules
{
    public static IReadOnlyList<IParcelPricingRule> Create() => new IParcelPricingRule[]
    {
        new SmallParcelPricingRule(),
        new MediumParcelPricingRule(),
        new LargeParcelPricingRule(),
        new ExtraLargeParcelPricingRule(),
        new HeavyParcelPricingRule(),
    };
}
