using System;
using FirstAML.ParcelShipping;
using Xunit;

namespace FirstAML.ParcelShipping.Tests;

public class ParcelTests
{
    [Theory]
    [InlineData(0, 5, 5)]
    [InlineData(5, 0, 5)]
    [InlineData(5, 5, 0)]
    [InlineData(-1, 5, 5)]
    public void Constructor_Throws_WhenAnyDimensionIsNotPositive(double length, double width, double height)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Parcel((decimal)length, (decimal)width, (decimal)height));
    }

    [Theory]
    [InlineData(5, 10, 3, 10)]
    [InlineData(20, 4, 4, 20)]
    [InlineData(1, 1, 99, 99)]
    public void MaxDimension_ReturnsLargestDimension(double length, double width, double height, double expected)
    {
        var parcel = new Parcel((decimal)length, (decimal)width, (decimal)height);

        Assert.Equal((decimal)expected, parcel.MaxDimension);
    }
}
