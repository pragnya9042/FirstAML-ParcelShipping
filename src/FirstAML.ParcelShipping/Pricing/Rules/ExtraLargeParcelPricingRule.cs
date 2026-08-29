namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>XL parcel: any dimension &gt;= 100cm. Flat cost of $25.</summary>
public sealed class ExtraLargeParcelPricingRule : IParcelPricingRule
{
    private const decimal MinDimensionCm = 100m;
    private const decimal FlatCost = 25m;

    public string ParcelType => "XL";

    public bool CanPrice(Parcel parcel) => parcel.MaxDimension >= MinDimensionCm;

    public decimal CalculateCost(Parcel parcel) => FlatCost;
}
