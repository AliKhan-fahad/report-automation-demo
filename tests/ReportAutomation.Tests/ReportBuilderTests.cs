using ReportAutomation;

namespace ReportAutomation.Tests;

public class ReportBuilderTests
{
    [Fact]
    public void Inclusive_window_and_stable_order_produce_repeatable_output()
    {
        ReportEntry[] entries = [
            new("B", "Open", new DateOnly(2026, 1, 1)),
            new("A", "Closed", new DateOnly(2026, 1, 2)),
            new("B", "Open", new DateOnly(2026, 1, 3))
        ];
        var from = new DateOnly(2026, 1, 1);
        var to = new DateOnly(2026, 1, 2);

        var report = ReportBuilder.Build(entries, from, to);
        Assert.Equal(2, report.Records);
        Assert.Equal(2, report.Rows);
        Assert.True(report.Csv.IndexOf("\"A\"", StringComparison.Ordinal) <
                    report.Csv.IndexOf("\"B\"", StringComparison.Ordinal));
        Assert.Equal(report, ReportBuilder.Build(entries, from, to));
    }

    [Fact]
    public void Escapes_table_cells_and_spreadsheet_formulas()
    {
        var report = ReportBuilder.Build([
            new("=SUM(A1)", "Needs|Review", new DateOnly(2026, 2, 1))
        ], null, null);

        Assert.Contains("'=SUM(A1)", report.Csv);
        Assert.Contains("Needs\\|Review", report.Markdown);
    }

    [Fact]
    public void Rejects_invalid_window_and_missing_fields()
    {
        Assert.Throws<ArgumentException>(() => ReportBuilder.Build([], new DateOnly(2026, 2, 1),
            new DateOnly(2026, 1, 1)));
        Assert.Throws<ArgumentException>(() => ReportBuilder.Build([
            new(null, "Open", new DateOnly(2026, 1, 1))
        ], null, null));
    }
}
