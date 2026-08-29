namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>
/// Base for pricing rules that charge a flat cost up to a weight allowance,
/// then a per-kg surcharge beyond it. Used by the four size-based rules
/// (Small/Medium/Large/XL) and by <see cref="HeavyParcelPricingRule"/>.
/// </summary>
/// <remarks>
/// Originally this assumed every rule charged the same $2/kg rate (that was
/// true for Small/Medium/Large/XL). When Heavy introduced a different rate
/// ($1/kg), the rate became a per-rule value instead of a fixed constant,
/// rather than duplicating this whole formula again just for Heavy.
/// </remarks>
public abstract class WeightSurchargePricingRuleBase : IParcelPricingRule
{
    protected abstract decimal FlatCost { get; }
    protected abstract decimal WeightAllowanceKg { get; }
    protected abstract decimal SurchargePerKgOverAllowance { get; }

    public abstract string ParcelType { get; }
    public abstract bool CanPrice(Parcel parcel);

    public decimal CalculateCost(Parcel parcel)
    {
        var cost = FlatCost;

        if (parcel.Weight > WeightAllowanceKg)
        {
            var excessWeight = parcel.Weight - WeightAllowanceKg;
            cost += excessWeight * SurchargePerKgOverAllowance;
        }

        return cost;
    }
}
