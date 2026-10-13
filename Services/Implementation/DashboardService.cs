using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.DashboardDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;
using Qlabs.Models.Entity;
using Testing_Module.Models.Entity;

namespace Qlabs.Services.Implementation
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _db;

        public DashboardService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync(DateTime? from, DateTime? to)
        {
            // ── Date range ────────────────────────────────────────────────────
            var utcNow = DateTime.UtcNow;
            var dateFrom = from.HasValue ? from.Value.Date : utcNow.Date;
            var dateTo   = to.HasValue ? to.Value.Date.AddDays(1).AddTicks(-1) : utcNow.Date.AddDays(1).AddTicks(-1);

            // ── Sequential async queries (EF Core DbContext is NOT thread-safe) ────
            var allRequests  = await _db.TestRequests.AsNoTracking()
                                         .Where(r => !r.IsDelete)
                                         .Include(r => r.SampleType)
                                         .Include(r => r.Division)
                                         .ToListAsync();

            var allReports   = await _db.TestReports.AsNoTracking()
                                         .Where(r => !r.IsDelete)
                                         .ToListAsync();

            var labLocations = await _db.LabLocations.AsNoTracking()
                                         .Where(l => !l.IsDelete)
                                         .ToListAsync();

            // ── Filter to date range ─────────────────────────────────────────
            var requests = allRequests
                .Where(r => r.ReceivedDate.Date >= dateFrom.Date && r.ReceivedDate.Date <= dateTo.Date)
                .ToList();

            var reports = allReports
                .Where(r => r.CreatedDate.HasValue && r.CreatedDate.Value.Date >= dateFrom.Date && r.CreatedDate.Value.Date <= dateTo.Date)
                .ToList();

            // ── KPIs ─────────────────────────────────────────────────────────
            int totalRequests     = requests.Count;
            int receivedRequests  = requests.Count(r => r.Status == TestRequestStatus.Received);
            int inProcessRequests = requests.Count(r => r.Status == TestRequestStatus.InProcess);
            int completedRequests = requests.Count(r => r.Status == TestRequestStatus.Completed);
            int rejectedRequests  = requests.Count(r => r.Status == TestRequestStatus.Rejected);

            int totalReports    = reports.Count;
            int draftReports    = reports.Count(r => r.Status == TestReportStatus.Draft);
            int pendingReports  = reports.Count(r => r.Status == TestReportStatus.PendingChecking || r.Status == TestReportStatus.PendingApproval);
            int approvedReports = reports.Count(r => r.Status == TestReportStatus.Approved);
            int rejectedRep     = reports.Count(r => r.Status == TestReportStatus.Reject);

            // ── Requests by status (bar chart) ────────────────────────────────
            var requestsByStatus = new List<StatusCountDto>
            {
                new() { Status = "Received",   Count = receivedRequests,  Color = "#3b82f6" },
                new() { Status = "In Process", Count = inProcessRequests, Color = "#f59e0b" },
                new() { Status = "Completed",  Count = completedRequests, Color = "#10b981" },
                new() { Status = "Rejected",   Count = rejectedRequests,  Color = "#ef4444" },
            };

            // ── Requests by priority (Pipeline View) ─────────────────────────
            int regularRequests   = requests.Count(r => r.ServiceTime == 0);
            int expressRequests   = requests.Count(r => r.ServiceTime == 1);
            int emergencyRequests = requests.Count(r => r.ServiceTime == 2);

            var requestsByPriority = new List<StatusCountDto>
            {
                new() { Status = "Regular",   Count = regularRequests,   Color = "#10b981" },
                new() { Status = "Express",   Count = expressRequests,   Color = "#f59e0b" },
                new() { Status = "Emergency", Count = emergencyRequests, Color = "#ef4444" },
            };

            // ── Reports by status (donut chart) ───────────────────────────────
            var reportsByStatus = new List<StatusCountDto>
            {
                new() { Status = "Draft",    Count = draftReports,    Color = "#94a3b8" },
                new() { Status = "Pending",  Count = pendingReports,  Color = "#f59e0b" },
                new() { Status = "Approved", Count = approvedReports, Color = "#10b981" },
                new() { Status = "Rejected", Count = rejectedRep,     Color = "#ef4444" },
            };

            // ── Requests over time (last 30 days, grouped by day) ─────────────
            var last30Days = utcNow.Date.AddDays(-29);
            var trendRequests = allRequests
                .Where(r => r.ReceivedDate >= last30Days)
                .GroupBy(r => r.ReceivedDate.Date)
                .OrderBy(g => g.Key)
                .Select(g => new MonthlyCountDto
                {
                    Month = g.Key.ToString("dd MMM", CultureInfo.InvariantCulture),
                    Count = g.Count()
                })
                .ToList();

            // ── Sample types from test requests ──────────────────────────────
            var allSampleTypes = await _db.SampleTypes.AsNoTracking().Where(st => !st.IsDelete).ToListAsync();
            var sampleTypeMap = allSampleTypes.ToDictionary(st => st.SampleId, st => st.SampleName);

            // Group by Sample Type name directly from the test requests with individual counts
            var topSampleTypes = allRequests
                .Select(r => r.SampleType?.SampleName ?? (sampleTypeMap.TryGetValue(r.SampleTypeId, out var sName) ? sName : "Unknown"))
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .GroupBy(name => name)
                .OrderByDescending(g => g.Count())
                .Select(g => new NameValueDto { Name = g.Key, Value = g.Count() })
                .ToList();

            // ── Lab location stats ───────────────────────────────────────────
            var labLocationStats = allReports
                .Where(r => r.LabLocationId.HasValue)
                .GroupBy(r => r.LabLocationId!.Value)
                .Select(g =>
                {
                    var loc = labLocations.FirstOrDefault(l => l.LabLocationId == g.Key);
                    return new NameValueDto
                    {
                        Name  = loc?.LabName ?? $"Lab #{g.Key}",
                        Value = g.Count()
                    };
                })
                .OrderByDescending(x => x.Value)
                .Take(6)
                .ToList();

            // ── Recent requests table (paginated in frontend, up to 100 in selected range) ─────────────
            var recentRequests = requests
                .OrderByDescending(r => r.ReceivedDate)
                .Take(100)
                .Select(r => new RecentRequestDto
                {
                    TestRequestId = r.TestRequestId,
                    BarCode       = r.BarCode,
                    TestReportNo  = r.TestReportNo,
                    ApplicantName = r.Division?.Name ?? r.ContactPersonName ?? "—",
                    SampleType    = r.SampleType?.SampleName ?? "—",
                    Status        = r.Status.ToString(),
                    ReceivedDate  = r.ReceivedDate.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    RequireDate   = r.RequireDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                })
                .ToList();

            // ── Recent activity feed (requests + reports merged, up to 50) ─────
            var requestActivities = allRequests
                .OrderByDescending(r => r.UpdateDate ?? r.CreatedDate)
                .Take(50)
                .Select(r => new RecentActivityDto
                {
                    Kind      = "Request",
                    Reference = r.BarCode.Length > 0 ? r.BarCode : $"REQ-{r.TestRequestId}",
                    Detail    = r.Division?.Name ?? r.ContactPersonName ?? "—",
                    Status    = r.Status.ToString(),
                    Date      = (r.UpdateDate ?? r.CreatedDate ?? DateTime.UtcNow)
                                    .ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                });

            var reportActivities = allReports
                .OrderByDescending(r => r.UpdateDate ?? r.CreatedDate)
                .Take(50)
                .Select(r => new RecentActivityDto
                {
                    Kind      = "Report",
                    Reference = r.BarCode.Length > 0 ? r.BarCode : $"RPT-{r.Id}",
                    Detail    = r.Remarks ?? $"Test Report #{r.Id}",
                    Status    = r.Status.ToString(),
                    Date      = (r.UpdateDate ?? r.CreatedDate ?? DateTime.UtcNow)
                                    .ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                });

            var recentActivity = requestActivities
                .Concat(reportActivities)
                .OrderByDescending(a => a.Date)
                .Take(50)
                .ToList();

            // ── Upcoming test results to complete ────────────────────────────
            var today = DateOnly.FromDateTime(utcNow.Date);
            var minRequireDate = today.AddDays(-7); // Include recent/overdue so filters can show them
            var reportMap = allReports
                .GroupBy(rep => rep.TestRequestId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.UpdateDate ?? x.CreatedDate).First());

            var upcomingTestResults = allRequests
                .Where(r => r.RequireDate >= minRequireDate)
                .OrderBy(r => r.RequireDate < today ? 1 : 0) // Upcoming first, then overdue
                .ThenBy(r => r.RequireDate)
                .ThenBy(r => r.RequireTime)
                .Take(100)
                .Select(r =>
                {
                    reportMap.TryGetValue(r.TestRequestId, out var rep);
                    var status = rep != null ? rep.Status : TestReportStatus.Draft;
                    string statusText = status switch
                    {
                        TestReportStatus.Draft           => "In Process",
                        TestReportStatus.PendingChecking => "Pending Checking",
                        TestReportStatus.PendingApproval => "Pending Approval",
                        TestReportStatus.Approved        => "Approved",
                        TestReportStatus.Reject          => "Rejected",
                        _                                => "In Process"
                    };

                    string priorityText = r.ServiceTime switch
                    {
                        1 => "Express",
                        2 => "Emergency",
                        _ => "Regular"
                    };

                    var reqDateOnly = r.RequireDate.ToDateTime(TimeOnly.MinValue);
                    int daysRemaining = (int)(reqDateOnly.Date - utcNow.Date).TotalDays;

                    return new UpcomingTestResultDto
                    {
                        TestRequestId = r.TestRequestId,
                        TestReportId  = rep?.Id,
                        TestReportNo  = !string.IsNullOrWhiteSpace(r.TestReportNo) ? r.TestReportNo : (rep?.BarCode ?? r.BarCode),
                        BarCode       = r.BarCode,
                        SampleType    = r.SampleType?.SampleName ?? "—",
                        Status        = statusText,
                        StatusCode    = (int)status,
                        Priority      = priorityText,
                        ServiceTime   = r.ServiceTime,
                        RequireDate   = r.RequireDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        RequireTime   = r.RequireTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                        DaysRemaining = daysRemaining,
                        ApplicantName = r.Division?.Name ?? r.ContactPersonName ?? "—",
                    };
                })
                .ToList();

            return new DashboardSummaryDto
            {
                TotalRequests       = totalRequests,
                ReceivedRequests    = receivedRequests,
                InProcessRequests   = inProcessRequests,
                CompletedRequests   = completedRequests,
                RejectedRequests    = rejectedRequests,
                TotalReports        = totalReports,
                DraftReports        = draftReports,
                PendingReports      = pendingReports,
                ApprovedReports     = approvedReports,
                RejectedReports     = rejectedRep,
                RequestsByStatus    = requestsByPriority,
                RequestsByPriority  = requestsByPriority,
                ReportsByStatus     = reportsByStatus,
                RequestsOverTime    = trendRequests,
                TopSampleTypes      = topSampleTypes,
                LabLocationStats    = labLocationStats,
                RecentRequests      = recentRequests,
                RecentActivity      = recentActivity,
                UpcomingTestResults = upcomingTestResults,
            };
        }
    }
}
