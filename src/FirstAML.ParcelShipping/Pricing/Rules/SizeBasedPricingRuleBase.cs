namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>
/// Base for the four size-based pricing rules (Small/Medium/Large/XL). Each
/// has its own flat cost, weight limit, and dimension check - but they all
/// apply the same "extra $2/kg over the weight limit" surcharge, so that
/// shared formula lives here once instead of being repeated in every rule.
/// </summary>
public abstract class SizeBasedPricingRuleBase : IParcelPricingRule
{
    private const decimal SurchargePerKgOverLimit = 2m;

    protected abstract decimal FlatCost { get; }
    protected abstract decimal WeightLimitKg { get; }

    public abstract string ParcelType { get; }
    public abstract bool CanPrice(Parcel parcel);

    public decimal CalculateCost(Parcel parcel)
    {
        var cost = FlatCost;

        if (parcel.Weight > WeightLimitKg)
        {
            var excessWeight = parcel.Weight - WeightLimitKg;
            cost += excessWeight * SurchargePerKgOverLimit;
        }

        return cost;
    }
}
