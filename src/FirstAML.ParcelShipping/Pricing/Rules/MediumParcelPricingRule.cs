namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>Medium parcel: all dimensions &lt; 50cm. Flat cost of $8.</summary>
public sealed class MediumParcelPricingRule : IParcelPricingRule
{
    private const decimal MaxDimensionCm = 50m;
    private const decimal FlatCost = 8m;

    public string ParcelType => "Medium";

    public bool CanPrice(Parcel parcel) => parcel.MaxDimension < MaxDimensionCm;

    public decimal CalculateCost(Parcel parcel) => FlatCost;
}
