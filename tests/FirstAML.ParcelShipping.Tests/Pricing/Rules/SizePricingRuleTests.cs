using FirstAML.ParcelShipping;
using FirstAML.ParcelShipping.Pricing.Rules;
using Xunit;

namespace FirstAML.ParcelShipping.Tests.Pricing.Rules;

public class SmallParcelPricingRuleTests
{
    private readonly SmallParcelPricingRule _rule = new();

    [Theory]
    [InlineData(5, 5, 5)]
    [InlineData(9.9, 9.9, 9.9)]
    public void CanPrice_ReturnsTrue_WhenAllDimensionsUnder10Cm(double l, double w, double h)
    {
        Assert.True(_rule.CanPrice(new Parcel((decimal)l, (decimal)w, (decimal)h, 0.5m)));
    }

    [Fact]
    public void CanPrice_ReturnsFalse_WhenABoundaryDimensionIsExactly10Cm()
    {
        // Assumption: "all dimensions < 10cm" is a strict inequality, so exactly
        // 10cm does not qualify as Small.
        Assert.False(_rule.CanPrice(new Parcel(10m, 5m, 5m, 0.5m)));
    }

    [Fact]
    public void CalculateCost_ReturnsFlatThreeDollars_WhenWithinWeightLimit()
    {
        Assert.Equal(3m, _rule.CalculateCost(new Parcel(5m, 5m, 5m, 1m)));
    }

    [Fact]
    public void CalculateCost_AddsSurcharge_WhenOverWeightLimit()
    {
        // Small's weight limit is 1kg. A 1.5kg parcel is 0.5kg over,
        // at $2/kg = $1 surcharge on top of the $3 flat cost.
        Assert.Equal(4m, _rule.CalculateCost(new Parcel(5m, 5m, 5m, 1.5m)));
    }

    [Fact]
    public void CalculateCost_NoSurcharge_WhenExactlyAtWeightLimit()
    {
        // Assumption: the surcharge applies strictly over the limit, so a
        // parcel weighing exactly the limit is not surcharged.
        Assert.Equal(3m, _rule.CalculateCost(new Parcel(5m, 5m, 5m, 1m)));
    }
}

public class MediumParcelPricingRuleTests
{
    private readonly MediumParcelPricingRule _rule = new();

    [Fact]
    public void CanPrice_ReturnsTrue_WhenAllDimensionsUnder50Cm() =>
        Assert.True(_rule.CanPrice(new Parcel(49.9m, 49.9m, 49.9m, 2m)));

    [Fact]
    public void CanPrice_ReturnsFalse_WhenABoundaryDimensionIsExactly50Cm() =>
        Assert.False(_rule.CanPrice(new Parcel(50m, 10m, 10m, 2m)));

    [Fact]
    public void CalculateCost_ReturnsFlatEightDollars_WhenWithinWeightLimit() =>
        Assert.Equal(8m, _rule.CalculateCost(new Parcel(20m, 20m, 20m, 3m)));

    [Fact]
    public void CalculateCost_AddsSurcharge_WhenOverWeightLimit()
    {
        // Medium's weight limit is 3kg. A 5kg parcel is 2kg over,
        // at $2/kg = $4 surcharge on top of the $8 flat cost.
        Assert.Equal(12m, _rule.CalculateCost(new Parcel(20m, 20m, 20m, 5m)));
    }
}

public class LargeParcelPricingRuleTests
{
    private readonly LargeParcelPricingRule _rule = new();

    [Fact]
    public void CanPrice_ReturnsTrue_WhenAllDimensionsUnder100Cm() =>
        Assert.True(_rule.CanPrice(new Parcel(99.9m, 99.9m, 99.9m, 4m)));

    [Fact]
    public void CanPrice_ReturnsFalse_WhenABoundaryDimensionIsExactly100Cm() =>
        Assert.False(_rule.CanPrice(new Parcel(100m, 50m, 50m, 4m)));

    [Fact]
    public void CalculateCost_ReturnsFlatFifteenDollars_WhenWithinWeightLimit() =>
        Assert.Equal(15m, _rule.CalculateCost(new Parcel(60m, 60m, 60m, 6m)));

    [Fact]
    public void CalculateCost_AddsSurcharge_WhenOverWeightLimit()
    {
        // Large's weight limit is 6kg. An 8kg parcel is 2kg over,
        // at $2/kg = $4 surcharge on top of the $15 flat cost.
        Assert.Equal(19m, _rule.CalculateCost(new Parcel(60m, 60m, 60m, 8m)));
    }
}

public class ExtraLargeParcelPricingRuleTests
{
    private readonly ExtraLargeParcelPricingRule _rule = new();

    [Fact]
    public void CanPrice_ReturnsTrue_WhenAnyDimensionIsAtLeast100Cm() =>
        Assert.True(_rule.CanPrice(new Parcel(100m, 10m, 10m, 5m)));

    [Fact]
    public void CanPrice_ReturnsFalse_WhenAllDimensionsUnder100Cm() =>
        Assert.False(_rule.CanPrice(new Parcel(99m, 99m, 99m, 5m)));

    [Fact]
    public void CalculateCost_ReturnsFlatTwentyFiveDollars_WhenWithinWeightLimit() =>
        Assert.Equal(25m, _rule.CalculateCost(new Parcel(150m, 10m, 10m, 10m)));

    [Fact]
    public void CalculateCost_AddsSurcharge_WhenOverWeightLimit()
    {
        // XL's weight limit is 10kg. A 15kg parcel is 5kg over,
        // at $2/kg = $10 surcharge on top of the $25 flat cost.
        Assert.Equal(35m, _rule.CalculateCost(new Parcel(150m, 10m, 10m, 15m)));
    }
}
