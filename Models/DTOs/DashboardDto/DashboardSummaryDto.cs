using System;
using System.Collections.Generic;

namespace Qlabs.Models.DTOs.DashboardDto
{
    // ── Top-level response ─────────────────────────────────────────────────────
    public class DashboardSummaryDto
    {
        // KPI counts
        public int TotalRequests { get; set; }
        public int ReceivedRequests { get; set; }
        public int InProcessRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int RejectedRequests { get; set; }

        public int TotalReports { get; set; }
        public int DraftReports { get; set; }
        public int PendingReports { get; set; }
        public int ApprovedReports { get; set; }
        public int RejectedReports { get; set; }

        // Charts
        public List<StatusCountDto> RequestsByStatus { get; set; } = new();
        public List<StatusCountDto> RequestsByPriority { get; set; } = new();
        public List<StatusCountDto> ReportsByStatus { get; set; } = new();
        public List<MonthlyCountDto> RequestsOverTime { get; set; } = new();
        public List<NameValueDto> TopSampleTypes { get; set; } = new();
        public List<NameValueDto> LabLocationStats { get; set; } = new();

        // Tables & feeds
        public List<RecentRequestDto> RecentRequests { get; set; } = new();
        public List<RecentActivityDto> RecentActivity { get; set; } = new();
        public List<UpcomingTestResultDto> UpcomingTestResults { get; set; } = new();
    }

    // ── Shared helper DTOs ─────────────────────────────────────────────────────
    public class StatusCountDto
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
        public string Color { get; set; } = string.Empty;
    }

    public class MonthlyCountDto
    {
        public string Month { get; set; } = string.Empty;   // e.g. "Sep 2026"
        public int Count { get; set; }
    }

    public class NameValueDto
    {
        public string Name { get; set; } = string.Empty;
        public int Value { get; set; }
    }

    // ── Table rows ─────────────────────────────────────────────────────────────
    public class RecentRequestDto
    {
        public int TestRequestId { get; set; }
        public string BarCode { get; set; } = string.Empty;
        public string TestReportNo { get; set; } = string.Empty;
        public string ApplicantName { get; set; } = string.Empty;
        public string SampleType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ReceivedDate { get; set; } = string.Empty;
        public string RequireDate { get; set; } = string.Empty;
    }

    public class RecentActivityDto
    {
        public string Kind { get; set; } = string.Empty;    // "Request" | "Report"
        public string Reference { get; set; } = string.Empty;
        public string Detail { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
    }

    public class UpcomingTestResultDto
    {
        public int TestRequestId { get; set; }
        public int? TestReportId { get; set; }
        public string TestReportNo { get; set; } = string.Empty;
        public string BarCode { get; set; } = string.Empty;
        public string SampleType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;      // "In Process", "Pending", "Approved", "Rejected"
        public int StatusCode { get; set; }                   // 0 = Draft/InProcess, 1 = Pending, 2 = Approved, 3 = Rejected
        public string Priority { get; set; } = string.Empty;    // "Regular", "Express", "Emergency"
        public int ServiceTime { get; set; }                  // 0 = Regular, 1 = Express, 2 = Emergency
        public string RequireDate { get; set; } = string.Empty; // "yyyy-MM-dd"
        public string RequireTime { get; set; } = string.Empty; // "HH:mm"
        public int DaysRemaining { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
    }
}
