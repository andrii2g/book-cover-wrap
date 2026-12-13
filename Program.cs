using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace BookCoverWrap;

internal static class Program
{
    private static readonly string[] RequiredOptions = ["--trim-width", "--trim-height", "--spine", "--bleed", "--output"];

    private static int Main(string[] args)
    {
        if (args is ["--help" or "-h"])
        {
            Console.WriteLine("Usage: BookCoverWrap --trim-width W --trim-height H --spine S --bleed B --output FILE");
            Console.WriteLine("Use millimetres and a period for decimals. Bleed may be zero.");
            return 0;
        }

        try
        {
            var options = ParseOptions(args);
            var layout = new CoverLayout(
                ReadMillimetres(options, "--trim-width"),
                ReadMillimetres(options, "--trim-height"),
                ReadMillimetres(options, "--spine"),
                ReadMillimetres(options, "--bleed", allowZero: true));

            string path = Path.GetFullPath(options["--output"]);
            SaveTemplate(CoverSvg.Create(layout), path);
            Console.WriteLine(FormattableString.Invariant($"Wrote a {layout.Width} × {layout.Height} mm cover blank to {path}"));
            return 0;
        }
        catch (ArgumentException error)
        {
            Console.Error.WriteLine(error.Message);
            Console.Error.WriteLine("Run with --help for usage.");
            return 2;
        }
        catch (OverflowException)
        {
            Console.Error.WriteLine("The combined dimensions are too large to generate a cover.");
            return 2;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            Console.Error.WriteLine($"Could not write the SVG. {error.Message}");
            return 1;
        }
    }

    private static Dictionary<string, string> ParseOptions(string[] args)
    {
        var options = new Dictionary<string, string>(StringComparer.Ordinal);
        for (int i = 0; i < args.Length; i += 2)
        {
            string name = args[i];
            if (!RequiredOptions.Contains(name))
                throw new ArgumentException($"Unknown option '{name}'.");

            if (i + 1 == args.Length || string.IsNullOrWhiteSpace(args[i + 1]) || args[i + 1].StartsWith("--", StringComparison.Ordinal))
                throw new ArgumentException($"Provide a value for {name}.");

            if (!options.TryAdd(name, args[i + 1]))
                throw new ArgumentException($"Provide {name} only once.");
        }

        foreach (string name in RequiredOptions)
        {
            if (!options.ContainsKey(name))
                throw new ArgumentException($"Missing required option {name}.");
        }

        return options;
    }

    private static decimal ReadMillimetres(Dictionary<string, string> options, string name, bool allowZero = false)
    {
        const NumberStyles style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
        if (!decimal.TryParse(options[name], style, CultureInfo.InvariantCulture, out decimal value)
            || value < 0 || (!allowZero && value == 0))
        {
            string range = allowZero ? "zero or greater" : "greater than zero";
            throw new ArgumentException($"{name} must be {range}. Enter millimetres using a period for decimals.");
        }

        return value;
    }

    private static void SaveTemplate(XDocument document, string path)
    {
        string directory = Path.GetDirectoryName(path)
            ?? throw new ArgumentException("--output must name an SVG file.");
        string temporaryPath = Path.Combine(directory, $".{Guid.NewGuid():N}.tmp");
        FileStream temporaryFile = File.Open(temporaryPath, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (temporaryFile)
            {
                using var writer = XmlWriter.Create(temporaryFile, new XmlWriterSettings
                {
                    Encoding = new UTF8Encoding(false),
                    Indent = true,
                    NewLineChars = "\n"
                });
                document.Save(writer);
            }

            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }
}
