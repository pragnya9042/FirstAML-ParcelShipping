namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>
/// Heavy parcel: $50 flat up to 50kg, plus $1/kg over that.
/// </summary>
/// <remarks>
/// Unlike the size-based rules, Heavy has no dimension requirement - it can
/// price any parcel by weight alone. It doesn't need one: because the
/// calculator always picks the cheapest applicable rule, Heavy is only ever
/// actually selected for a parcel where its flat rate beats that parcel's
/// size-based rule plus its (steeper, $2/kg) weight surcharge. A cheap, light
/// parcel will simply never find Heavy's $50 flat cost competitive.
/// </remarks>
public sealed class HeavyParcelPricingRule : WeightSurchargePricingRuleBase
{
    protected override decimal FlatCost => 50m;
    protected override decimal WeightAllowanceKg => 50m;
    protected override decimal SurchargePerKgOverAllowance => 1m;

    public override string ParcelType => "Heavy";

    public override bool CanPrice(Parcel parcel) => true;
}
