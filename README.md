# Report Automation Demo

An original .NET command-line program that turns fictional JSON records into a Markdown report and a CSV summary.

## Run

Requires .NET 9 SDK. From this folder, run:

    dotnet run -- sample-data.json output

The program writes output/report.md and output/summary.csv. You can pass a different input file and output directory.

## What it demonstrates

Input validation, grouped aggregation, repeatable report generation, CSV escaping, and safe handling of spreadsheet formula prefixes.

## Scope

Written from scratch with fictional sample data. It contains no employer code, reports, customer records, or production templates.
