namespace FirstAML.ParcelShipping.Pricing.Rules;

/// <summary>Small parcel: all dimensions &lt; 10cm. Flat cost of $3.</summary>
public sealed class SmallParcelPricingRule : IParcelPricingRule
{
    private const decimal MaxDimensionCm = 10m;
    private const decimal FlatCost = 3m;

    public string ParcelType => "Small";

    public bool CanPrice(Parcel parcel) => parcel.MaxDimension < MaxDimensionCm;

    public decimal CalculateCost(Parcel parcel) => FlatCost;
}
