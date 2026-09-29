var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));
var app = builder.Build();
app.UseCors();

var reports = new List<Report>
{
    new("rep-1", "Revenue by month", "user-1", new { metric = "revenue", groupBy = "month" }, "private"),
    new("rep-2", "Signup conversion", "user-1", new { metric = "conversion", groupBy = "channel" }, "team")
};
var runs = new List<ReportRun>();

app.MapGet("/api/reports", () => Results.Ok(reports));
app.MapPost("/api/reports", (CreateReport input) =>
{
    var report = new Report($"rep-{reports.Count + 1}", input.Name, "user-1", input.Definition, input.Visibility);
    reports.Add(report);
    return Results.Created($"/api/reports/{report.Id}", report);
});

app.MapPost("/api/reports/{reportId}/query", (string reportId, ReportFilters filters) =>
{
    if ((filters.To.ToDateTime(TimeOnly.MinValue) - filters.From.ToDateTime(TimeOnly.MinValue)).TotalDays > 366) return Results.BadRequest("Date range too large.");
    return Results.Ok(new
    {
        reportId,
        filters,
        rows = new[] { new MetricRow("Jan", 124000), new MetricRow("Feb", 138500), new MetricRow("Mar", 161200) }
    });
});

app.MapPost("/api/reports/{reportId}/export", (string reportId, ExportRequest input) =>
{
    var run = new ReportRun($"run-{runs.Count + 1}", reportId, input.Format, ExportStatus.Queued, null, DateTimeOffset.UtcNow);
    runs.Add(run);
    return Results.Accepted($"/api/runs/{run.Id}", run);
});

app.MapGet("/api/runs", () => Results.Ok(runs));
app.Run();

record Report(string Id, string Name, string OwnerId, object Definition, string Visibility);
record ReportRun(string Id, string ReportId, ExportFormat Format, ExportStatus Status, string? OutputUrl, DateTimeOffset CreatedAt);
record CreateReport(string Name, object Definition, string Visibility);
record ReportFilters(DateOnly From, DateOnly To, string? Segment);
record ExportRequest(ExportFormat Format, ReportFilters Filters);
record MetricRow(string Label, int Value);
enum ExportFormat { Csv, Pdf }
enum ExportStatus { Queued, Running, Complete, Failed }
