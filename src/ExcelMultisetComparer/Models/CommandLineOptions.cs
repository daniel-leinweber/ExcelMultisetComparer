using System.Globalization;

namespace ExcelMultisetComparer.Models;

internal sealed class CommandLineOptions
{
    public string LeftPath { get; private set; } = string.Empty;

    public string RightPath { get; private set; } = string.Empty;

    public string SheetName { get; private set; } = string.Empty;

    public string FirstCellEquals { get; private set; } = string.Empty;

    public int SkipRows { get; private set; }

    public int SampleSize { get; private set; } = 10;

    public bool TrimValues { get; private set; } = true;

    public bool IgnoreCase { get; private set; }

    public bool IgnoreEmptyRows { get; private set; } = true;

    public bool ShowHelp { get; private set; }

    public static CommandLineOptions Parse(string[] args)
    {
        var options = new CommandLineOptions();

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--left":
                case "-l":
                    options.LeftPath = ReadValue(args, ref i, args[i]);
                    break;

                case "--right":
                case "-r":
                    options.RightPath = ReadValue(args, ref i, args[i]);
                    break;

                case "--sheet":
                case "-s":
                    options.SheetName = ReadValue(args, ref i, args[i]);
                    break;

                case "--skipRows":
                    options.SkipRows = ParseInt(ReadValue(args, ref i, args[i]), args[i]);
                    break;

                case "--firstCellEquals":
                    options.FirstCellEquals = ReadValue(args, ref i, args[i]);
                    break;

                case "--sampleSize":
                    options.SampleSize = ParseInt(ReadValue(args, ref i, args[i]), args[i]);
                    break;

                case "--caseInsensitive":
                    options.IgnoreCase = true;
                    break;

                case "--preserveWhitespace":
                    options.TrimValues = false;
                    break;

                case "--includeEmptyRows":
                    options.IgnoreEmptyRows = false;
                    break;

                case "--help":
                case "-h":
                case "/?":
                    options.ShowHelp = true;
                    break;

                default:
                    throw new ArgumentException($"Unknown option '{args[i]}'.");
            }
        }

        return options;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(LeftPath))
        {
            throw new ArgumentException("Missing required option --left.");
        }

        if (string.IsNullOrWhiteSpace(RightPath))
        {
            throw new ArgumentException("Missing required option --right.");
        }

        if (File.Exists(LeftPath) == false)
        {
            throw new ArgumentException($"Left file does not exist: {LeftPath}");
        }

        if (File.Exists(RightPath) == false)
        {
            throw new ArgumentException($"Right file does not exist: {RightPath}");
        }

        if (SkipRows < 0)
        {
            throw new ArgumentException("--skipRows must be 0 or greater.");
        }

        if (SampleSize < 1)
        {
            throw new ArgumentException("--sampleSize must be 1 or greater.");
        }
    }

    private static string ReadValue(string[] args, ref int index, string optionName)
    {
        if (index + 1 >= args.Length)
        {
            throw new ArgumentException($"{optionName} requires a value.");
        }

        index++;
        return args[index];
    }

    private static int ParseInt(string value, string optionName)
    {
        if (
            int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result)
            == false
        )
        {
            throw new ArgumentException($"{optionName} requires an integer value.");
        }

        return result;
    }
}
