using System;
using System.Collections.Generic;
using FirstAML.ParcelShipping;
using Xunit;

namespace FirstAML.ParcelShipping.Tests;

public class ShippingOrderCalculatorTests
{
    private readonly ShippingOrderCalculator _calculator = new();

    [Fact]
    public void CalculateCost_Throws_WhenParcelsIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => _calculator.CalculateCost(null!));
    }

    [Fact]
    public void CalculateCost_Throws_WhenOrderIsEmpty()
    {
        Assert.Throws<ArgumentException>(() => _calculator.CalculateCost(Array.Empty<Parcel>()));
    }

    [Fact]
    public void CalculateCost_ReturnsCorrectIndividualCosts_ForAMixedOrder()
    {
        var parcels = new[]
        {
            new Parcel(5m, 5m, 5m),      // Small: $3
            new Parcel(40m, 40m, 40m),   // Medium: $8
            new Parcel(90m, 90m, 90m),   // Large: $15
            new Parcel(120m, 10m, 10m),  // XL: $25
        };

        var quote = _calculator.CalculateCost(parcels);

        Assert.Equal(4, quote.ParcelCosts.Count);
        Assert.Equal("Small", quote.ParcelCosts[0].ParcelType);
        Assert.Equal(3m, quote.ParcelCosts[0].Cost);
        Assert.Equal("Medium", quote.ParcelCosts[1].ParcelType);
        Assert.Equal(8m, quote.ParcelCosts[1].Cost);
        Assert.Equal("Large", quote.ParcelCosts[2].ParcelType);
        Assert.Equal(15m, quote.ParcelCosts[2].Cost);
        Assert.Equal("XL", quote.ParcelCosts[3].ParcelType);
        Assert.Equal(25m, quote.ParcelCosts[3].Cost);
    }

    [Fact]
    public void CalculateCost_TotalCost_IsSumOfIndividualParcelCosts()
    {
        var parcels = new[]
        {
            new Parcel(5m, 5m, 5m),     // $3
            new Parcel(5m, 5m, 5m),     // $3
            new Parcel(40m, 40m, 40m),  // $8
        };

        var quote = _calculator.CalculateCost(parcels);

        Assert.Equal(14m, quote.TotalCost);
    }

    [Fact]
    public void CalculateCost_SingleParcelOrder_ReturnsOneLineItem()
    {
        var quote = _calculator.CalculateCost(new[] { new Parcel(5m, 5m, 5m) });

        Assert.Single(quote.ParcelCosts);
        Assert.Equal(3m, quote.TotalCost);
    }
}
