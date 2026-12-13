namespace BookCoverWrap;

internal sealed class CoverLayout
{
    public CoverLayout(decimal trimWidth, decimal trimHeight, decimal spineWidth, decimal bleed)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(trimWidth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(trimHeight);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(spineWidth);
        ArgumentOutOfRangeException.ThrowIfNegative(bleed);

        TrimWidth = trimWidth;
        TrimHeight = trimHeight;
        SpineWidth = spineWidth;
        Bleed = bleed;

        LeftFold = TrimLeft + trimWidth;
        RightFold = LeftFold + spineWidth;
        TrimRight = RightFold + trimWidth;
        TrimBottom = TrimTop + trimHeight;
        Width = TrimRight + bleed;
        Height = TrimBottom + bleed;
    }

    public decimal TrimWidth { get; }
    public decimal TrimHeight { get; }
    public decimal SpineWidth { get; }
    public decimal Bleed { get; }
    public decimal Width { get; }
    public decimal Height { get; }
    public decimal TrimLeft => Bleed;
    public decimal TrimTop => Bleed;
    public decimal TrimRight { get; }
    public decimal TrimBottom { get; }
    public decimal LeftFold { get; }
    public decimal RightFold { get; }
}
