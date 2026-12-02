# Report Generation Pipeline Demo

An original .NET 9 command-line report generator that converts fictional JSON records into deterministic Markdown and CSV summaries. It separates pure report composition from file I/O so the same logic can be called by a manual command or a future scheduler.

> **Independent portfolio work.** In SIEHS report automation I have worked on report templates, validation, scheduled/manual generation, rendering, and distribution. This repository contains only an invented input format and local file output. It does not use SIEHS templates, SQL procedures, recipients, or credentials.

**Professional context:** The reporting platform work described in my résumé spans .NET 8, React/TypeScript, SQL Server, Quartz.NET, and PDF/PNG rendering. I contributed report integrations, run validation, UI changes, and scheduling/distribution work. This CLI demonstrates the core composition step without those production services.

## Architecture

```mermaid
flowchart LR
  Input[Sample JSON] --> Validate[Parse and validate]
  Validate --> Filter[Inclusive date filter]
  Filter --> Group[Group category and status]
  Group --> Render[ReportBuilder]
  Render --> Markdown[report.md]
  Render --> CSV[summary.csv]
```

`ReportBuilder.Build` is pure: identical input and date window produce identical content. Category/status rows are sorted ordinally; Markdown table cells and CSV fields are escaped. CSV cells beginning with spreadsheet formula characters are prefixed to prevent formula execution. Each output file is written to a temporary file and moved into place after successful generation. A failed input validation does not replace prior reports.

This is a **single-process CLI**, not a Quartz scheduler or email service. In a production platform, a scheduler would invoke the builder through an application service, persist run state, render PDFs/images, and distribute to approved recipients. Those are architecture seams, not features claimed by this sample.

## Run

Requires .NET 9 SDK. From this folder, run:

    dotnet run -- sample-data.json output
    dotnet run -- sample-data.json output 2026-01-01 2026-12-31

The optional date range is inclusive and uses `yyyy-MM-dd`. The program writes `output/report.md` and `output/summary.csv`.

## What it demonstrates

Input validation, date-window aggregation, stable ordering, Markdown/CSV escaping, spreadsheet formula protection, and replace-on-success file output. Run `dotnet test tests/ReportAutomation.Tests/ReportAutomation.Tests.csproj` for the core report rules.

## Scope

The repository contains sample records only. No employer code or operational data is present.
