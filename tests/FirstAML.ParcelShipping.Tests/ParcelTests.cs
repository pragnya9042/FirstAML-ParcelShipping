using System;
using FirstAML.ParcelShipping;
using Xunit;

namespace FirstAML.ParcelShipping.Tests;

public class ParcelTests
{
    [Theory]
    [InlineData(0, 5, 5, 1)]
    [InlineData(5, 0, 5, 1)]
    [InlineData(5, 5, 0, 1)]
    [InlineData(-1, 5, 5, 1)]
    public void Constructor_Throws_WhenAnyDimensionIsNotPositive(double length, double width, double height, double weight)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Parcel((decimal)length, (decimal)width, (decimal)height, (decimal)weight));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_Throws_WhenWeightIsNotPositive(double weight)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Parcel(5m, 5m, 5m, (decimal)weight));
    }

    [Theory]
    [InlineData(5, 10, 3, 10)]
    [InlineData(20, 4, 4, 20)]
    [InlineData(1, 1, 99, 99)]
    public void MaxDimension_ReturnsLargestDimension(double length, double width, double height, double expected)
    {
        var parcel = new Parcel((decimal)length, (decimal)width, (decimal)height, 1m);

        Assert.Equal((decimal)expected, parcel.MaxDimension);
    }
}
