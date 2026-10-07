# 35. Analytics & Reporting Dashboard (.NET + React)

An ASP.NET Core (`net8.0`) and React TypeScript learning app for saved reports, validated date filters, chart data, export jobs, and report visibility. It is the .NET twin of `newcodex3-35-analytics-reporting-dashboard`.

## What is inside

| Path | What it is |
| --- | --- |
| `server/Program.cs` | The whole minimal API in 49 lines: reports, a query with a 366-day range limit, queued exports, a run list |
| `server/AnalyticsReporting.Api.csproj` | Web SDK, `net8.0`, no package references |
| `client/` | A hardcoded dashboard mock; it does not call the API |
| `docs/upskill.md` | Trace, findings, cross-stack comparison, exercises |

The query returns constant rows. Exports are recorded as `Queued` and never processed, and their filters are discarded. Visibility is stored but not enforced. Schedules and email are not implemented.

Inferred and not run: `dotnet run --project server` with a .NET 8 SDK.

Start with [docs/upskill.md](docs/upskill.md).
