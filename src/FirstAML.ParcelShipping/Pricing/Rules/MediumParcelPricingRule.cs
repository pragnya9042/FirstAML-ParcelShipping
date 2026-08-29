namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>
/// Medium parcel: all dimensions &lt; 50cm. $8 flat, plus $2/kg over the 3kg weight limit.
/// </summary>
public sealed class MediumParcelPricingRule : SizeBasedPricingRuleBase
{
    private const decimal MaxDimensionCm = 50m;

    protected override decimal FlatCost => 8m;
    protected override decimal WeightLimitKg => 3m;

    public override string ParcelType => "Medium";

    public override bool CanPrice(Parcel parcel) => parcel.MaxDimension < MaxDimensionCm;
}
