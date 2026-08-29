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
        Assert.True(_rule.CanPrice(new Parcel((decimal)l, (decimal)w, (decimal)h)));
    }

    [Fact]
    public void CanPrice_ReturnsFalse_WhenABoundaryDimensionIsExactly10Cm()
    {
        // Assumption: "all dimensions < 10cm" is a strict inequality, so exactly
        // 10cm does not qualify as Small.
        Assert.False(_rule.CanPrice(new Parcel(10m, 5m, 5m)));
    }

    [Fact]
    public void CalculateCost_ReturnsThreeDollars()
    {
        Assert.Equal(3m, _rule.CalculateCost(new Parcel(5m, 5m, 5m)));
    }
}

public class MediumParcelPricingRuleTests
{
    private readonly MediumParcelPricingRule _rule = new();

    [Fact]
    public void CanPrice_ReturnsTrue_WhenAllDimensionsUnder50Cm() =>
        Assert.True(_rule.CanPrice(new Parcel(49.9m, 49.9m, 49.9m)));

    [Fact]
    public void CanPrice_ReturnsFalse_WhenABoundaryDimensionIsExactly50Cm() =>
        Assert.False(_rule.CanPrice(new Parcel(50m, 10m, 10m)));

    [Fact]
    public void CalculateCost_ReturnsEightDollars() =>
        Assert.Equal(8m, _rule.CalculateCost(new Parcel(20m, 20m, 20m)));
}

public class LargeParcelPricingRuleTests
{
    private readonly LargeParcelPricingRule _rule = new();

    [Fact]
    public void CanPrice_ReturnsTrue_WhenAllDimensionsUnder100Cm() =>
        Assert.True(_rule.CanPrice(new Parcel(99.9m, 99.9m, 99.9m)));

    [Fact]
    public void CanPrice_ReturnsFalse_WhenABoundaryDimensionIsExactly100Cm() =>
        Assert.False(_rule.CanPrice(new Parcel(100m, 50m, 50m)));

    [Fact]
    public void CalculateCost_ReturnsFifteenDollars() =>
        Assert.Equal(15m, _rule.CalculateCost(new Parcel(60m, 60m, 60m)));
}

public class ExtraLargeParcelPricingRuleTests
{
    private readonly ExtraLargeParcelPricingRule _rule = new();

    [Fact]
    public void CanPrice_ReturnsTrue_WhenAnyDimensionIsAtLeast100Cm() =>
        Assert.True(_rule.CanPrice(new Parcel(100m, 10m, 10m)));

    [Fact]
    public void CanPrice_ReturnsFalse_WhenAllDimensionsUnder100Cm() =>
        Assert.False(_rule.CanPrice(new Parcel(99m, 99m, 99m)));

    [Fact]
    public void CalculateCost_ReturnsTwentyFiveDollars() =>
        Assert.Equal(25m, _rule.CalculateCost(new Parcel(150m, 10m, 10m)));
}
