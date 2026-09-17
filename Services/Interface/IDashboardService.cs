using System;
using System.Threading.Tasks;
using Qlabs.Models.DTOs.DashboardDto;

namespace Qlabs.Services.Interface
{
    public interface IDashboardService
    {
        /// <summary>
        /// Returns a full aggregated dashboard summary.
        /// </summary>
        /// <param name="from">Inclusive start of date range (UTC). Defaults to today (00:00) if null.</param>
        /// <param name="to">Inclusive end of date range (UTC). Defaults to today (23:59:59) if null.</param>
        Task<DashboardSummaryDto> GetSummaryAsync(DateTime? from, DateTime? to);
    }
}
