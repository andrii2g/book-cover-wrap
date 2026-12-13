using System.Xml.Linq;

namespace BookCoverWrap;

internal static class CoverSvg
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";
    private static readonly decimal[] ScaleLengths = [100, 50, 20, 10, 5, 2, 1];

    public static XDocument Create(CoverLayout layout)
    {
        decimal strokeWidth = Math.Min(0.25m, Math.Min(layout.TrimWidth, layout.TrimHeight) / 30);
        decimal dashLength = Math.Min(2, layout.TrimHeight / 8);
        var guides = new XElement(Svg + "g",
            new XAttribute("fill", "none"),
            new XAttribute("stroke", "#222"),
            new XAttribute("stroke-width", strokeWidth));

        // The viewport clips the outer half of the blank outline.
        var blankOutline = Rectangle("blank-outline", 0, 0, layout.Width, layout.Height);
        blankOutline.SetAttributeValue("stroke-width", strokeWidth * 2);
        guides.Add(blankOutline);

        if (layout.Bleed > 0)
        {
            blankOutline.SetAttributeValue("stroke", "#666");
            guides.Add(Rectangle("trim-outline", layout.TrimLeft, layout.TrimTop,
                layout.TrimRight - layout.TrimLeft, layout.TrimHeight));
        }

        guides.Add(new XElement(Svg + "g",
            new XAttribute("id", "folds"),
            new XAttribute("stroke-dasharray", FormattableString.Invariant($"{dashLength} {dashLength / 2}")),
            Line(layout.LeftFold, layout.TrimTop, layout.LeftFold, layout.TrimBottom),
            Line(layout.RightFold, layout.TrimTop, layout.RightFold, layout.TrimBottom)));

        decimal centerY = layout.TrimTop + layout.TrimHeight / 2;
        decimal spineCenter = layout.LeftFold + layout.SpineWidth / 2;
        decimal coverFont = Math.Min(4, Math.Min(layout.TrimWidth / 12, layout.TrimHeight / 10));
        decimal spineFont = Math.Min(4, Math.Min(layout.SpineWidth / 3, layout.TrimHeight / 7));
        var spineLabel = Label("Spine", spineCenter, centerY, spineFont);
        spineLabel.SetAttributeValue("transform", FormattableString.Invariant($"rotate(-90 {spineCenter} {centerY})"));

        return new XDocument(new XElement(Svg + "svg",
            new XAttribute("width", FormattableString.Invariant($"{layout.Width}mm")),
            new XAttribute("height", FormattableString.Invariant($"{layout.Height}mm")),
            new XAttribute("viewBox", FormattableString.Invariant($"0 0 {layout.Width} {layout.Height}")),
            new XAttribute("overflow", "hidden"),
            new XAttribute("role", "img"),
            new XAttribute("aria-labelledby", "title"),
            new XAttribute("aria-describedby", "description"),
            new XAttribute("font-family", "sans-serif"),
            new XElement(Svg + "title", new XAttribute("id", "title"), "Book cover wrap"),
            new XElement(Svg + "desc", new XAttribute("id", "description"),
                "The back cover, spine and front cover share two dashed fold lines. " +
                "Measure the distance between the scale bar's end ticks to check print size."),
            guides,
            Label("Back cover", layout.TrimLeft + layout.TrimWidth / 2, centerY, coverFont),
            spineLabel,
            Label("Front cover", layout.RightFold + layout.TrimWidth / 2, centerY, coverFont),
            ScaleCheck(layout, strokeWidth)));
    }

    private static XElement ScaleCheck(CoverLayout layout, decimal guideWidth)
    {
        decimal availableWidth = layout.TrimWidth * 0.8m;
        decimal length = ScaleLengths.FirstOrDefault(value => value <= availableWidth, availableWidth);
        decimal center = layout.TrimLeft + layout.TrimWidth / 2;
        decimal left = center - length / 2;
        decimal right = left + length;
        decimal y = layout.TrimTop + layout.TrimHeight * 0.75m;
        decimal halfTick = Math.Min(1, layout.TrimHeight / 30);
        string text = FormattableString.Invariant($"{length:G29} mm");
        decimal fontSize = Math.Min(3, Math.Min(layout.TrimHeight / 15, layout.TrimWidth / (text.Length + 2)));
        var bar = Line(left, y, right, y);
        bar.SetAttributeValue("id", "scale-bar");

        return new XElement(Svg + "g",
            new XAttribute("id", "print-scale-check"),
            new XElement(Svg + "g",
                new XAttribute("stroke", "#222"),
                new XAttribute("stroke-width", guideWidth),
                bar,
                Line(left, y - halfTick, left, y + halfTick),
                Line(right, y - halfTick, right, y + halfTick)),
            Label(text, center, y + halfTick + fontSize, fontSize));
    }

    private static XElement Rectangle(string id, decimal x, decimal y, decimal width, decimal height) =>
        new(Svg + "rect", new XAttribute("id", id), new XAttribute("x", x), new XAttribute("y", y),
            new XAttribute("width", width), new XAttribute("height", height));

    private static XElement Line(decimal x1, decimal y1, decimal x2, decimal y2) =>
        new(Svg + "line", new XAttribute("x1", x1), new XAttribute("y1", y1),
            new XAttribute("x2", x2), new XAttribute("y2", y2));

    private static XElement Label(string text, decimal x, decimal y, decimal fontSize) =>
        new(Svg + "text", new XAttribute("x", x), new XAttribute("y", y),
            new XAttribute("font-size", fontSize), new XAttribute("text-anchor", "middle"),
            new XAttribute("dominant-baseline", "middle"), new XAttribute("fill", "#222"), text);
}
