# First AML Parcel Shipping

A C# library that calculates the cost of shipping an order of parcels for a
courier company, built incrementally against a set of evolving requirements.

## Usage

```csharp
var calculator = new ShippingOrderCalculator();

var quote = calculator.CalculateCost(
    parcels: new[]
    {
        new Parcel(length: 5, width: 5, height: 5, weight: 1),
        new Parcel(length: 40, width: 40, height: 40, weight: 2),
    },
    useSpeedyShipping: true
);

// quote.ParcelCosts       -> per-parcel type + cost
// quote.AdditionalCharges -> e.g. the speedy shipping surcharge, as its own line item
// quote.TotalCost         -> order total, including any additional charges
```

## Design

**Cheapest rule wins.** Parcels are priced by asking every configured
`IParcelPricingRule` whether it applies, then picking the *cheapest*
applicable result (`ParcelPricingCalculator`). This was chosen over
classifying a parcel into a single fixed category up front, for two reasons:

1. The brief states the cheapest option should always be selected for a
   parcel, and categories genuinely overlap - a small parcel technically
   satisfies the Small, Medium *and* Large size thresholds, and (once weight
   surcharges exist) a small-but-very-heavy parcel can end up cheaper priced
   as Heavy than as Small.
2. It keeps the design open to new categories being added later without
   touching existing rules or introducing ordering-dependent `if/else` logic.
   Heavy, in particular, needed no dimension check of its own at all - it
   just always offers a price, and cheapest-wins naturally only picks it
   when it's genuinely the better deal.

**Shared weight-surcharge logic.** Small/Medium/Large/XL all charge a flat
cost plus a per-kg surcharge over a weight allowance; Heavy uses the same
shape with different numbers (including a different per-kg rate). That
shared formula lives once in `WeightSurchargePricingRuleBase`, rather than
being repeated in every rule. This base originally hardcoded a single $2/kg
rate (true for all four size-based rules); when Heavy needed a different
rate ($1/kg), the rate became a configurable value per rule instead of a
fixed constant.

**Additional charges as named line items.** `ShippingCharge` is a generic
"named cost adjustment" (a label + an amount), used for the speedy shipping
surcharge. It's deliberately generic rather than named specifically for
speedy shipping, because the brief describes both surcharges and discounts
the same way: "listed as a separate item in the output, with its associated
cost/saving." A discount would use the same shape with a negative amount.

## Assumptions

- Dimension thresholds are strictly exclusive as written ("all dimensions
  < 10cm"), so a parcel with a dimension of exactly 10cm does not qualify as
  Small; similarly, weight surcharges apply strictly *over* the allowance,
  so a parcel weighing exactly the limit is not surcharged.
- Dimensions and weight must be strictly positive; a parcel with a zero or
  negative value throws at construction rather than being priced.
- An order must contain at least one parcel; an empty order throws.
- Dimensions, weight, and costs are represented as `decimal`, not `double`,
  to avoid floating-point rounding issues in monetary values.
- Speedy shipping's surcharge is implemented as equal to the order's parcel
  total, since doubling the order means adding one more multiple of that
  total as a separate line item.
- Heavy has no dimension restriction, since the brief ties it to overweight
  parcels generally rather than a specific size category.

## Testing

The `tests/FirstAML.ParcelShipping.Tests` project uses xUnit. Run `dotnet
test` from the repo root.

## Completed steps

1. Size-based pricing (Small/Medium/Large/XL)
2. Speedy shipping surcharge
3. Weight-based surcharges per size category
4. Heavy parcel type

## Next steps: Step 5 (discounts)

Not implemented yet, by choice - I'd rather submit a clean, tested solution
to Steps 1-4 than rush this one.

Small mania and Medium mania are each straightforward on their own. The
tricky part is that Mixed mania can use any parcel, including ones the
other two discounts could also use - so picking the true best combination
across all three at once is a real optimisation problem, not a quick fix.

Happy to walk through my thinking on this in more detail.
