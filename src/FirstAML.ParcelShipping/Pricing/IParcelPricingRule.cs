namespace FirstAML.ParcelShipping.Pricing;

/// <summary>
/// A single, self-contained pricing rule for one parcel category (e.g. "Small").
/// </summary>
/// <remarks>
/// Design note: rather than classifying a parcel into exactly one category and
/// then pricing it, each rule independently answers "can I price this parcel?"
/// and "what would it cost?". <see cref="ParcelPricingCalculator"/> asks every
/// rule and picks the cheapest applicable result.
///
/// This matters because the brief states the cheapest option for a parcel
/// should always be selected - and because parcel categories can genuinely
/// overlap (e.g. a small parcel technically also satisfies the Medium and
/// Large size thresholds). Picking-the-cheapest handles that overlap
/// correctly without needing brittle "else if" ordering, and it means new
/// categories (like a future "Heavy" type) can be added as one new rule,
/// without touching any existing rule.
/// </remarks>
public interface IParcelPricingRule
{
    /// <summary>The category name attached to the parcel in the output, e.g. "Small".</summary>
    string ParcelType { get; }

    /// <summary>Whether this rule is able to price the given parcel at all.</summary>
    bool CanPrice(Parcel parcel);

    /// <summary>
    /// The cost for this parcel under this rule. Only meaningful when
    /// <see cref="CanPrice"/> has returned true for the same parcel.
    /// </summary>
    decimal CalculateCost(Parcel parcel);
}
