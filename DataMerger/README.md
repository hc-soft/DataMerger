# DataMerger

A C# library that merges several data sources on a common key, row by row. A source can be a CSV file, a fixed width file, an Excel file or a SQL query, and one merge can mix them.

```csharp
using DataMerger;
using DataMerger.Connectors;
using DataMerger.Connectors.Options;

var merger = new FileMerger();

merger.AddConnector(new CSVFileConnector(new CsvConnectorOptions()
{
    Filename = "customers.csv",
    KeyColumnsName = new string[] { "id" },
    Source = "c."                                   // prefix of the columns in the result
}));

merger.AddConnector(new FixedWidthFileConnector(new FixedWidthConnectorOptions()
{
    Filename = "cities.txt",
    KeyColumnsName = new string[] { "id" },
    Header = new string[] { "id(0:4)", "city(4:10)" },  // name(start:length)
    HasHeader = false,
    Source = "t."
}));

merger.Open();
Console.WriteLine(string.Join(";", merger.Columns));
while (!merger.EndOfData)
{
    merger.FillData();
    Console.WriteLine(string.Join(";", merger.GetData().Select(x => x.Value)));
    merger.ReadLine();
}
merger.Close();
```

## Connectors

| Source | Connector | Options |
| --- | --- | --- |
| CSV file | `CSVFileConnector` | `CsvConnectorOptions`: `Delimiter`, `Quoted`, `Quote` |
| Fixed width file | `FixedWidthFileConnector` | `FixedWidthConnectorOptions` |
| Excel file (.xlsx) | `ExcelFileConnector` | `ExcelConnectorOptions` |
| SQL Server or MySQL query | `SqlConnector` | `SqlConnectorOptions`: `DatabaseType`, `ConnectionString`, `CommandText` |

Options common to all connectors:

| Option | Content |
| --- | --- |
| `KeyColumnsName` | Columns of the key. Add `:long` to compare as numbers, for example `id:long` |
| `Source` | Prefix added to the column names in the result |
| `HasHeader` | `true` (default) if the first row holds the column names |
| `Header` | Column names, when the source has no header |

## Also in the library

- `SortFile`, to sort a large file by chunks: the merge reads each source in the order of its key
- Synchronous and asynchronous methods
- Options read from JSON, with `FileMerger.Merge(json, outputFile)` to run a whole merge

## Build and test

```
dotnet build DataMerger/DataMerger.csproj -f netstandard2.0
dotnet test DataMerger.Test
```

The library targets .NET Standard 2.0 / 2.1, .NET Framework and .NET. The tests expect Windows paths.

No credential is stored in this repository. The SQL Server test is skipped unless `DATAMERGER_TEST_SQL_CONNECTION_STRING` holds the connection string of a database with a table `DataMergerTest (id, name)`.

## Project status

Written between 2020 and 2024. Before publication, bugs found by the tests were fixed with Claude Code: opening a merge failed on the key columns, the default CSV separator was no longer `;`, and Excel values moved to the left after an empty cell. Some dependencies are old: update them before using the library in production.

## License

[Apache 2.0](LICENSE)
