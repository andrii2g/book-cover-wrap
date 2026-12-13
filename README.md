# Book Cover Wrap

Generate a full-size SVG template for a paperback cover. The template shows the outer bleed, the back and front panels, the spine folds, and a scale bar for checking the print.

## Generate a template

With the .NET 10 SDK installed, run this command from the repository root.

```sh
dotnet run -- --trim-width 148 --trim-height 210 --spine 10 --bleed 3 --output cover.svg
```

Enter the finished width and height of one panel, the measured spine width, and the outer bleed in millimetres. Use a period for decimal values, such as `10.5`. Trim dimensions and spine width must be positive. Bleed can be zero. Set `--output` to the destination SVG path. The command replaces an existing file at that path.

The blank is twice the trim width plus the spine width and two bleed allowances. Its height is the trim height plus two bleed allowances. The panels run left to right as back, spine, and front, with bleed around the outer perimeter.

## Check the sample

Open the [bundled A5 example](examples/a5-10mm-spine.svg) in a browser. With 148 × 210 mm trim, a 10 mm spine, and 3 mm bleed, the SVG is **312 × 216 mm**. The fold lines are **151 mm** and **161 mm** from the left edge of the blank.

For a physical check, set the page to A3 landscape and print at **Actual size (100%)**. Measure from the centre of one scale bar end tick to the centre of the other. The sample should measure **100 mm** between those points.
