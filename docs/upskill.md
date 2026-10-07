# Analytics Reporting .NET Upskill Notes

The whole API is [server/Program.cs](../server/Program.cs): 49 lines of ASP.NET Core minimal APIs (`net8.0`). It mirrors the TypeScript twin (`newcodex3-35-analytics-reporting-dashboard`), with stronger date typing and a range limit. Nothing was built or run for this guide; framework defaults are marked **(verify)**.

## 1. Program.cs Trace

| Lines | What it does | Notes |
| --- | --- | --- |
| 1-4 | Builder, allow-any CORS | No auth, no health route |
| 6-11 | Two reports (`private` and `team`) with anonymous-object definitions; empty `runs` | Visibility is stored but never checked |
| 13 | `GET /api/reports` | Returns all reports |
| 14-19 | `POST /api/reports` with `Name`, `Definition` (`object`), `Visibility` from the body; owner hardcoded; 201 + Location | No validation; the client chooses visibility |
| 21-30 | `POST /api/reports/{reportId}/query`: rejects spans over 366 days with `BadRequest`, else returns constant rows | `reportId` is echoed but never looked up |
| 32-37 | `POST /api/reports/{reportId}/export`: records a `Queued` run and returns `Results.Accepted("/api/runs/{id}", run)` | The Location URL points at a route that does not exist |
| 39 | `GET /api/runs` | All runs |
| 42-49 | Records and enums: `ReportFilters(DateOnly From, DateOnly To, string? Segment)`, `ExportFormat { Csv, Pdf }`, `ExportStatus` | `ReportRun` has **no filters field** |

## 2. Findings

| ID | Finding | Evidence | Fix |
| --- | --- | --- | --- |
| N-F1 | Inverted ranges pass the size check | Line 23 computes `To - From`; a negative span is never `> 366` | Also reject `To < From` |
| N-F2 | Export filters are bound, then discarded | Line 34 builds `ReportRun` without `input.Filters` | Store them; a worker cannot reproduce the export otherwise |
| N-F3 | Export filters skip the range rule | The 366-day check exists only in the query route | One shared validator |
| N-F4 | `Accepted` Location points to a missing route | Lines 36 and 39; only `GET /api/runs` exists | Add `GET /api/runs/{id}` |
| N-F5 | Report ID not checked on query or export | Lines 21, 32 | 404 for unknown reports |
| N-F6 | Visibility is client-chosen and never enforced | Lines 16, 13 | Enforce on list, query, and export |
| N-F7 | Definition is an unvalidated `object` | Line 44 | Typed `ReportDefinition(Metric, GroupBy)` with an allow-list |
| N-F8 | `List<T>` mutated across threads | Lines 17, 35 | Lock, or a database |

## 3. Behaviour to Expect (read, not run)

| Request | Expected |
| --- | --- |
| `"from": "2026-02-30"` | 400 from `DateOnly` binding **(verify)** |
| `"from": "2026-03-01", "to": "1990-01-01"` | 200 with rows (N-F1) |
| `"format": "Csv"` as a string | 400 unless a string enum converter is registered; enums bind from numbers by default **(verify)** |
| Export response | 202 with `Location: /api/runs/run-N`, which then returns 404 |
| `Definition` round trip | Stored as a `JsonElement` and re-serialized as the same JSON **(verify)** |

## 4. Cross-Stack Comparison

| Concern | .NET (this repo) | TypeScript twin |
| --- | --- | --- |
| Date parsing | `DateOnly` binding | any string (verified: `"banana"` accepted) |
| Max window | 366 days | none |
| Inverted range | accepted | accepted (verified) |
| Visibility | stored from the client | dropped by zod (not in the schema) |
| Export filters | discarded | stored |
| Export Location header | yes, but it 404s | none |
| Invalid input | 400 from binding **(verify)** | 500 HTML (verified) |

## 5. Exercises

**N1. Order check.** Goal: reject `To < From` with `Results.ValidationProblem`. Check: `2026 -> 1990` returns 400.

**N2. One filter validator.** Goal: extract `static IResult? Validate(ReportFilters f)` and call it from query and export. Check: a 400-day export is rejected exactly like a 400-day query.

**N3. Keep the filters.** Goal: add `ReportFilters Filters` to `ReportRun`. Check: `GET /api/runs` shows the filters each export was requested with.

**N4. Poll route.** Goal: `app.MapGet("/api/runs/{id}", ...)`. Check: the Location header from an export now resolves to 200.

**N5. Typed definitions.** Goal: replace `object Definition` with `record ReportDefinition(string Metric, string GroupBy)` and check both against allow-lists. Check: `{"sql":"..."}` fails binding or validation.

**N6. Background worker (design).** Goal: sketch a `BackgroundService` that claims `Queued` runs. Note that records are immutable, so you will replace items rather than mutate them. Check: explain how two worker instances avoid processing the same run.

## 6. Production Checklist

- Materialized aggregate tables or views for dashboard reads.
- A queued export worker with output storage and retention.
- CSV formula escaping on string cells (`= + - @`), without corrupting negative numbers.
- Schedules with an IANA timezone and a recipient permission check at send time.
- Ownership and visibility enforced on list, query, **and** export.

## 7. Interview Prompts

- Why should exports be asynchronous, and why is 202 the right status?
- How do you prevent arbitrary query execution while still letting users save reports?
- How would you speed up a dashboard over millions of rows?
- Why does `(To - From).TotalDays > 366` let an inverted range through?

## Verification Notes

Refined on 2026-10-06 by reading `Program.cs` next to the TypeScript twin, whose behaviour was verified by running it. No `dotnet` commands were run. The client is a hardcoded mock, and its `tsconfig.json` extends a base file that exists only in the parent monorepo.
