namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>
/// Large parcel: all dimensions &lt; 100cm. $15 flat, plus $2/kg over the 6kg weight limit.
/// </summary>
public sealed class LargeParcelPricingRule : WeightSurchargePricingRuleBase
{
    private const decimal MaxDimensionCm = 100m;

    protected override decimal FlatCost => 15m;
    protected override decimal WeightAllowanceKg => 6m;
    protected override decimal SurchargePerKgOverAllowance => 2m;

    public override string ParcelType => "Large";

    public override bool CanPrice(Parcel parcel) => parcel.MaxDimension < MaxDimensionCm;
}
