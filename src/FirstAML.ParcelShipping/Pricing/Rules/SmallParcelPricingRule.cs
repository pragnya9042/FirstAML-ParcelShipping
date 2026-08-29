namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>
/// Small parcel: all dimensions &lt; 10cm. $3 flat, plus $2/kg over the 1kg weight limit.
/// </summary>
public sealed class SmallParcelPricingRule : SizeBasedPricingRuleBase
{
    private const decimal MaxDimensionCm = 10m;

    protected override decimal FlatCost => 3m;
    protected override decimal WeightLimitKg => 1m;

    public override string ParcelType => "Small";

    public override bool CanPrice(Parcel parcel) => parcel.MaxDimension < MaxDimensionCm;
}
