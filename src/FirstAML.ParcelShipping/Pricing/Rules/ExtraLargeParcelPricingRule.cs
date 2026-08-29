namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>
/// XL parcel: any dimension &gt;= 100cm. $25 flat, plus $2/kg over the 10kg weight limit.
/// </summary>
public sealed class ExtraLargeParcelPricingRule : WeightSurchargePricingRuleBase
{
    private const decimal MinDimensionCm = 100m;

    protected override decimal FlatCost => 25m;
    protected override decimal WeightAllowanceKg => 10m;
    protected override decimal SurchargePerKgOverAllowance => 2m;

    public override string ParcelType => "XL";

    public override bool CanPrice(Parcel parcel) => parcel.MaxDimension >= MinDimensionCm;
}
