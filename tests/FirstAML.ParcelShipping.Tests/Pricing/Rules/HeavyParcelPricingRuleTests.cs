using FirstAML.ParcelShipping;
using FirstAML.ParcelShipping.Pricing.Rules;
using Xunit;

namespace FirstAML.ParcelShipping.Tests.Pricing.Rules;

public class HeavyParcelPricingRuleTests
{
    private readonly HeavyParcelPricingRule _rule = new();

    [Fact]
    public void CanPrice_ReturnsTrue_RegardlessOfDimensions()
    {
        // Heavy has no size restriction - it can price any parcel by weight alone.
        Assert.True(_rule.CanPrice(new Parcel(5m, 5m, 5m, 60m)));
        Assert.True(_rule.CanPrice(new Parcel(200m, 200m, 200m, 60m)));
    }

    [Fact]
    public void CalculateCost_ReturnsFlatFiftyDollars_WhenAtOrUnder50Kg()
    {
        Assert.Equal(50m, _rule.CalculateCost(new Parcel(50m, 50m, 50m, 50m)));
    }

    [Fact]
    public void CalculateCost_AddsSurcharge_WhenOver50Kg()
    {
        // 60kg is 10kg over the 50kg allowance, at $1/kg = $10 surcharge on top of $50 flat.
        Assert.Equal(60m, _rule.CalculateCost(new Parcel(50m, 50m, 50m, 60m)));
    }
}
