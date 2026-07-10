namespace ExcelMultisetComparer.Output;

internal sealed class UsageWriter
{
    public void Write()
    {
        Console.WriteLine(
            """
            ExcelMultisetComparer

            Compares two .xlsx/.xlsm workbooks as normalized row multisets by reading the Open XML data directly.
            Row order is ignored, duplicate row counts are preserved.

            Required:
              --left, -l <path>                 Left Excel file.
              --right, -r <path>                Right Excel file.

            Optional:
              --sheet, -s <name>                Compare only one worksheet. By default all worksheet names from both files are compared.
              --skipRows <count>                Skip this many rows from the top of each used worksheet range. Default: 0.
              --firstCellEquals <value>         Compare only rows whose normalized column A value equals this value.
              --caseInsensitive                 Compare text case-insensitively.
              --preserveWhitespace              Do not trim leading or trailing whitespace.
              --includeEmptyRows                Include empty rows that are present in the worksheet XML.
              --sampleSize <count>              Number of distinct differences to print per side. Default: 10.
              --help, -h                        Show this help.

            Exit codes:
              0  Equal as normalized multisets.
              1  Differences found.
              2  Invalid arguments or comparison error.

            Examples:
              ExcelMultisetComparer.exe --left old.xlsx --right new.xlsx
              ExcelMultisetComparer.exe -l old.xlsx -r new.xlsx --sheet Worksheet1 --firstCellEquals DoB
            """
        );
    }
}
