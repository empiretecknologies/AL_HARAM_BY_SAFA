using Empire_ERP.Core.Entities;
using Empire_ERP.Core.Interfaces;
using Empire_ERP.Core.Services;
using Empire_ERP.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Empire_ERP.Controllers
{
    [CheckSession]
    public class DashboardController : BaseController
    {
        public IDashboardService _dashboardService { get; set; }
        public DashboardController(IDashboardService dashboardService, IMenuService menuService, IBaseService baseService) : base(menuService, baseService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public IActionResult Index(string duration = "Month")
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return StatusCode(StatusCodes.Status403Forbidden);
            }
            var data = _dashboardService.GetDashboard(CommonHelper.GetValues(HttpContext), duration);
            return PartialView((DashboardViewModel)data.data);
        }

        [HttpGet]
        public JsonResult GetBranch()
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new { data = "Access denied", msgType = 2 });
            }
            try
            {
                // Same data source as PartyReports / SalesInvoiceReport.GetBranch
                var data = DropdownService.GetBranchForStockReport();
                return Json(new { data = data, msgType = 1 });
            }
            catch (Exception ex)
            {
                string _catchMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    _catchMessage += "<br/>" + ex.InnerException.Message;
                }
                return Json(new { data = _catchMessage, msgType = 2 });
            }
        }

        [HttpGet]
        public JsonResult GetBankPosition(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetBankPosition(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetCashPosition(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetCashPosition(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetReceivables(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetReceivables(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetPayables(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetPayables(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetInventory(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetInventory(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetSaleOrders(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetSaleOrders(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetTotalSales(string fromDate, string toDate, string duration = "Month", string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetTotalSales(common, fromDate, toDate, duration);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetSalesByCategory(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetSalesByCategory(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetDailyReceived(string fromDate, string toDate, string duration = "Month", string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetDailyReceived(common, fromDate, toDate, duration);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetBuyerReceivables(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetBuyerReceivables(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetVendorPayables(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetVendorPayables(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetPendingSaleOrders(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetPendingSaleOrders(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetBranchWiseExpenditure(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetBranchWiseExpenditure(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetContractualAccounting(string fromDate, string toDate, string bcode = null, string duration = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetContractualAccounting(common, fromDate, toDate, duration);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetContractsResult(string fromDate, string toDate)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var data = _dashboardService.GetContractsResult(CommonHelper.GetValues(HttpContext), fromDate, toDate);
            return Json(data);
        }
    }
}
