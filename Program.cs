using System.Text;
using System.Text.Json;

var inputPath = args.ElementAtOrDefault(0) ?? "sample-data.json";
var outputDirectory = args.ElementAtOrDefault(1) ?? "output";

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
catch (JsonException exception)
{
    Console.Error.WriteLine($"Invalid JSON: {exception.Message}");
    return 1;
}

if (entries.Any(x => string.IsNullOrWhiteSpace(x.Category) ||
                     string.IsNullOrWhiteSpace(x.Status)))
{
    Console.Error.WriteLine("Every row needs a category and status.");
    return 1;
}

var summary = entries
    .GroupBy(x => new { x.Category, x.Status })
    .Select(group => new SummaryRow(group.Key.Category, group.Key.Status, group.Count()))
    .OrderBy(x => x.Category).ThenBy(x => x.Status)
    .ToArray();

Directory.CreateDirectory(outputDirectory);
var markdown = new StringBuilder();
markdown.AppendLine("# Sample Operations Report");
markdown.AppendLine();
markdown.AppendLine($"Records: {entries.Count}");
markdown.AppendLine();
markdown.AppendLine("| Category | Status | Count |");
markdown.AppendLine("| --- | --- | ---: |");
foreach (var row in summary)
    markdown.AppendLine($"| {row.Category.Replace("|", "\\|")} | {row.Status.Replace("|", "\\|")} | {row.Count} |");

File.WriteAllText(Path.Combine(outputDirectory, "report.md"), markdown.ToString());
var csv = new StringBuilder("Category,Status,Count\n");
foreach (var row in summary)
    csv.AppendLine($"{Csv(row.Category)},{Csv(row.Status)},{row.Count}");
File.WriteAllText(Path.Combine(outputDirectory, "summary.csv"), csv.ToString());

Console.WriteLine($"Wrote {summary.Length} summary rows to {outputDirectory}.");
return 0;

static string Csv(string value)
{
    var safe = value.Length > 0 && "=+-@".Contains(value[0]) ? "'" + value : value;
    return "\"" + safe.Replace("\"", "\"\"") + "\"";
}

record ReportEntry(string Category, string Status, DateOnly Date);
record SummaryRow(string Category, string Status, int Count);
