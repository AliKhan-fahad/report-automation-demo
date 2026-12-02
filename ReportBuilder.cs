using System.Text;

namespace ReportAutomation;

public sealed record ReportEntry(string? Category, string? Status, DateOnly Date);
public sealed record SummaryRow(string Category, string Status, int Count);
public sealed record BuiltReport(int Records, int Rows, string Markdown, string Csv);

public static class ReportBuilder
{
    public static BuiltReport Build(IReadOnlyList<ReportEntry> entries, DateOnly? from, DateOnly? to)
    {
        if (from > to) throw new ArgumentException("The from date must not exceed the to date.");
        if (entries.Any(x => x is null || string.IsNullOrWhiteSpace(x.Category) ||
                             string.IsNullOrWhiteSpace(x.Status) || x.Date == default))
            throw new ArgumentException("Every row needs a category, status, and valid date.");

        var selected = entries.Where(x => (!from.HasValue || x.Date >= from) &&
                                          (!to.HasValue || x.Date <= to)).ToArray();
        var rows = selected
            .GroupBy(x => (Category: x.Category!.Trim(), Status: x.Status!.Trim()))
            .Select(group => new SummaryRow(group.Key.Category, group.Key.Status, group.Count()))
            .OrderBy(x => x.Category, StringComparer.Ordinal)
            .ThenBy(x => x.Status, StringComparer.Ordinal)
            .ToArray();

        var markdown = new StringBuilder("# Sample Operations Report\n\n");
        markdown.AppendLine($"Period: {from?.ToString("yyyy-MM-dd") ?? "all"} to {to?.ToString("yyyy-MM-dd") ?? "all"}");
        markdown.AppendLine($"Records: {selected.Length}");
        markdown.AppendLine("\n| Category | Status | Count |\n| --- | --- | ---: |");
        foreach (var row in rows)
            markdown.AppendLine($"| {Markdown(row.Category)} | {Markdown(row.Status)} | {row.Count} |");

        var csv = new StringBuilder("Category,Status,Count\n");
        foreach (var row in rows)
            csv.AppendLine($"{Csv(row.Category)},{Csv(row.Status)},{row.Count}");
        return new(selected.Length, rows.Length, markdown.ToString(), csv.ToString());
    }

    private static string Markdown(string value) => value.Replace("\\", "\\\\")
        .Replace("|", "\\|").Replace("\r", " ").Replace("\n", " ");

    private static string Csv(string value)
    {
        var safe = value.TrimStart().Length > 0 && "=+-@".Contains(value.TrimStart()[0])
            ? "'" + value : value;
        return "\"" + safe.Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ") + "\"";
    }
}
