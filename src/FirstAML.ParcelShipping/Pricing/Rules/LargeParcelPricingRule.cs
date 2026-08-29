namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>Large parcel: all dimensions &lt; 100cm. Flat cost of $15.</summary>
public sealed class LargeParcelPricingRule : IParcelPricingRule
{
    private const decimal MaxDimensionCm = 100m;
    private const decimal FlatCost = 15m;

    public string ParcelType => "Large";

    public bool CanPrice(Parcel parcel) => parcel.MaxDimension < MaxDimensionCm;

    public decimal CalculateCost(Parcel parcel) => FlatCost;
}
