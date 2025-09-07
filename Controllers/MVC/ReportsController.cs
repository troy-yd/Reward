using Microsoft.AspNetCore.Mvc;
using Reward.Models.DTOs;
using Reward.Services.Interfaces;

namespace Reward.Controllers.MVC
{
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        // 報表主頁面
        public IActionResult Index()
        {
            return View();
        }

        // 獲取會員成長統計 API
        [HttpGet]
        public async Task<IActionResult> GetMemberGrowthStats()
        {
            try
            {
                var stats = await _reportService.GetMemberGrowthStatsAsync();
                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"載入會員成長統計時發生錯誤: {ex.Message}" });
            }
        }

        // 獲取點數使用統計 API
        [HttpGet]
        public async Task<IActionResult> GetPointUsageStats(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                var stats = await _reportService.GetPointUsageStatsAsync(startDate, endDate);
                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"載入點數使用統計時發生錯誤: {ex.Message}" });
            }
        }

        // 獲取集點卡統計 API
        [HttpGet]
        public async Task<IActionResult> GetLoyaltyCardStats(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                var stats = await _reportService.GetLoyaltyCardStatsAsync(startDate, endDate);
                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"載入集點卡統計時發生錯誤: {ex.Message}" });
            }
        }

        // 獲取綜合報表 API
        [HttpGet]
        public async Task<IActionResult> GetComprehensiveReport(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                var report = await _reportService.GetComprehensiveReportAsync(startDate, endDate);
                return Json(new { success = true, data = report });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"載入綜合報表時發生錯誤: {ex.Message}" });
            }
        }

        // 導出Excel報表 (未來實作)
        [HttpGet]
        public async Task<IActionResult> ExportToExcel(string reportType, DateTime? startDate = null, DateTime? endDate = null)
        {
            // TODO: 實作Excel導出功能
            return Json(new { success = false, message = "Excel 導出功能尚未實作" });
        }
    }
}