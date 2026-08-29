using System;

namespace FirstAML.ParcelShipping;

/// <summary>
/// Represents a physical parcel by its dimensions (centimetres) and weight (kilograms).
/// </summary>
/// <remarks>
/// Assumption: dimensions and weight must be strictly positive. A parcel with
/// a zero or negative value is not physically meaningful, so we fail fast at
/// construction rather than let it silently flow through pricing.
/// </remarks>
public sealed record Parcel
{
    public decimal Length { get; }
    public decimal Width { get; }
    public decimal Height { get; }
    public decimal Weight { get; }

    public Parcel(decimal length, decimal width, decimal height, decimal weight)
    {
        if (length <= 0) throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");
        if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width), "Width must be greater than zero.");
        if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height), "Height must be greater than zero.");
        if (weight <= 0) throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be greater than zero.");

        Length = length;
        Width = width;
        Height = height;
        Weight = weight;
    }

    /// <summary>
    /// The largest of the parcel's three dimensions. Size-based pricing rules
    /// are expressed as "all dimensions &lt; X", which is equivalent to
    /// "the largest dimension &lt; X" - so this is the one value pricing rules need.
    /// </summary>
    public decimal MaxDimension => Math.Max(Length, Math.Max(Width, Height));
}
