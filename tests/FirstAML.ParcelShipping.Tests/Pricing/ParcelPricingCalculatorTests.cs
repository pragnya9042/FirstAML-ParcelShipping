using System;
using System.Collections.Generic;
using FirstAML.ParcelShipping;
using FirstAML.ParcelShipping.Pricing;
using Xunit;

namespace FirstAML.ParcelShipping.Tests.Pricing;

public class ParcelPricingCalculatorTests
{
    [Fact]
    public void Constructor_Throws_WhenRulesIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => new ParcelPricingCalculator(null!));
    }

    [Fact]
    public void Constructor_Throws_WhenRulesIsEmpty()
    {
        Assert.Throws<ArgumentException>(() => new ParcelPricingCalculator(Array.Empty<IParcelPricingRule>()));
    }

    [Fact]
    public void PriceParcel_PicksCheapestApplicableRule_WhenMultipleRulesOverlap()
    {
        // A tiny parcel technically satisfies the Small, Medium AND Large size
        // thresholds ("all dimensions < 10/50/100"). The calculator must pick
        // the cheapest of the applicable rules (Small, $3) rather than an
        // arbitrarily-ordered one.
        var calculator = new ParcelPricingCalculator(DefaultPricingRules.Create());
        var tinyParcel = new Parcel(5m, 5m, 5m, 0.5m);

        var result = calculator.PriceParcel(tinyParcel);

        Assert.Equal("Small", result.ParcelType);
        Assert.Equal(3m, result.Cost);
    }

    [Fact]
    public void PriceParcel_Throws_WhenNoRuleCanPriceTheParcel()
    {
        var calculator = new ParcelPricingCalculator(new IParcelPricingRule[] { new NeverApplicableRule() });

        Assert.Throws<InvalidOperationException>(() => calculator.PriceParcel(new Parcel(5m, 5m, 5m, 0.5m)));
    }

    private sealed class NeverApplicableRule : IParcelPricingRule
    {
        public string ParcelType => "Never";
        public bool CanPrice(Parcel parcel) => false;
        public decimal CalculateCost(Parcel parcel) => 0m;
    }
}
