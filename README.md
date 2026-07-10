# ExcelMultisetComparer

## Overview

Command-line helper that compares two `.xlsx` / `.xlsm` workbooks as normalized row multisets by reading the Open XML data directly.
Row order is ignored, but duplicate row counts are preserved.

The tool is intentionally generic. It does not know about a specific file type or row marker.
It compares worksheet cell values from the Open XML `sheetData` entries, resolving shared strings and inline strings.
Styles, column widths, workbook metadata, and formatting-only differences are ignored.

## Usage

```powershell
ExcelMultisetComparer.exe --left old.xlsx --right new.xlsx
```

Useful options:

| Parameter              | Description                                                               | Default    |
| ---------------------- | ------------------------------------------------------------------------- | ---------- |
| `--left`, `-l`         | Left Excel file.                                                          | Required   |
| `--right`, `-r`        | Right Excel file.                                                         | Required   |
| `--sheet`, `-s`        | Compare only one worksheet by name.                                       | All sheets |
| `--skipRows`           | Skip rows from the top of each used worksheet range.                      | `0`        |
| `--firstCellEquals`    | Compare only rows whose normalized column A value equals the given value. | Disabled   |
| `--caseInsensitive`    | Compare values case-insensitively.                                        | `false`    |
| `--preserveWhitespace` | Keep leading and trailing whitespace.                                     | Trimmed    |
| `--includeEmptyRows`   | Include empty rows that are present in the worksheet XML.                 | Ignored    |
| `--sampleSize`         | Number of distinct differences printed per side.                          | `10`       |

## Examples

```powershell
ExcelMultisetComparer.exe --left old.xlsx --right new.xlsx
ExcelMultisetComparer.exe -l old.xlsx -r new.xlsx --sheet Worksheet1 --firstCellEquals DoB
```

## Exit Codes

| Code | Meaning                                |
| ---- | -------------------------------------- |
| `0`  | Equal as normalized multisets.         |
| `1`  | Differences found.                     |
| `2`  | Invalid arguments or comparison error. |
