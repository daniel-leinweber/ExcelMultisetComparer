using ExcelMultisetComparer.Application;
using ExcelMultisetComparer.Models;
using ExcelMultisetComparer.Output;

namespace ExcelMultisetComparer;

public static class Program
{
    public static int Main(string[] args)
    {
        var usageWriter = new UsageWriter();

        try
        {
            var options = CommandLineOptions.Parse(args);

            if (options.ShowHelp)
            {
                usageWriter.Write();
                return 0;
            }

            options.Validate();

            return ExcelMultisetComparerApp.CreateDefault().Run(options);
        }
        catch (ArgumentException ex)
        {
            Console.Error.WriteLine($"Invalid arguments: {ex.Message}");
            Console.Error.WriteLine();
            usageWriter.Write();
            return 2;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Comparison failed.");
            Console.Error.WriteLine(ex);
            return 2;
        }
    }
}
