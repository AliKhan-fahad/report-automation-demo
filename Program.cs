using System.Text.Json;
using ReportAutomation;

var inputPath = args.ElementAtOrDefault(0) ?? "sample-data.json";
var outputDirectory = args.ElementAtOrDefault(1) ?? "output";
if (args.Length > 4 ||
    (args.Length > 2 && !DateOnly.TryParseExact(args[2], "yyyy-MM-dd", out _)) ||
    (args.Length > 3 && !DateOnly.TryParseExact(args[3], "yyyy-MM-dd", out _)))
{
    Console.Error.WriteLine("Usage: dotnet run -- [input.json] [output-dir] [from yyyy-MM-dd] [to yyyy-MM-dd]");
    return 1;
}
var from = args.Length > 2 ? DateOnly.ParseExact(args[2], "yyyy-MM-dd") : (DateOnly?)null;
var to = args.Length > 3 ? DateOnly.ParseExact(args[3], "yyyy-MM-dd") : (DateOnly?)null;

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"Input file not found: {inputPath}");
    return 1;
}

List<ReportEntry> entries;
try
{
    entries = JsonSerializer.Deserialize<List<ReportEntry>>(File.ReadAllText(inputPath),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
}
catch (Exception exception) when (exception is JsonException or IOException)
{
    Console.Error.WriteLine($"Invalid JSON: {exception.Message}");
    return 1;
}

try
{
    var report = ReportBuilder.Build(entries, from, to);
    Directory.CreateDirectory(outputDirectory);
    WriteAtomically(Path.Combine(outputDirectory, "report.md"), report.Markdown);
    WriteAtomically(Path.Combine(outputDirectory, "summary.csv"), report.Csv);
    Console.WriteLine($"Wrote {report.Records} records and {report.Rows} summary rows to {outputDirectory}.");
    return 0;
}
catch (ArgumentException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}

static void WriteAtomically(string path, string content)
{
    var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
    try
    {
        File.WriteAllText(temporary, content);
        File.Move(temporary, path, overwrite: true);
    }
    finally
    {
        if (File.Exists(temporary)) File.Delete(temporary);
    }
}
