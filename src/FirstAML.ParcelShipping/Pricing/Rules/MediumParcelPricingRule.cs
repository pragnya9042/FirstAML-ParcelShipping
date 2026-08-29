namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>
/// Medium parcel: all dimensions &lt; 50cm. $8 flat, plus $2/kg over the 3kg weight limit.
/// </summary>
public sealed class MediumParcelPricingRule : WeightSurchargePricingRuleBase
{
    private const decimal MaxDimensionCm = 50m;

    protected override decimal FlatCost => 8m;
    protected override decimal WeightAllowanceKg => 3m;
    protected override decimal SurchargePerKgOverAllowance => 2m;

    public override string ParcelType => "Medium";

    public override bool CanPrice(Parcel parcel) => parcel.MaxDimension < MaxDimensionCm;
}
