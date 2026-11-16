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
        public JsonResult GetTotalSalesKpi(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetTotalSalesKpi(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetCashSales(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetCashSales(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetCardSales(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetCardSales(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetTotalBills(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetTotalBills(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetShopWiseSales(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetShopWiseSales(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetSalesTrend(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetSalesTrend(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetCategoryWiseSales(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetCategoryWiseSales(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetTopPerformingShops(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetTopPerformingShops(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetLowestPerformingShops(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetLowestPerformingShops(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetPaymentMethodAnalysis(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetPaymentMethodAnalysis(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetShopWiseCustomerCount(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetShopWiseCustomerCount(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetShopWiseReturnCount(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetShopWiseReturnCount(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetAverageBillValue(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetAverageBillValue(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetSizeWiseStock(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetSizeWiseStock(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetColorWiseStock(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetColorWiseStock(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetCategoryWiseStock(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetCategoryWiseStock(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetLowStockAlerts(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetLowStockAlerts(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetTopSellingItems(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetTopSellingItems(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetStockByShop(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetStockByShop(common, fromDate, toDate);
            return Json(data);
        }

        [HttpGet]
        public JsonResult GetTotalStock(string fromDate, string toDate, string bcode = null)
        {
            if (!CommonHelper.HasDashboardAccess(HttpContext))
            {
                return Json(new MyHttpResponseMessage { msgType = 2, msg = "Access denied" });
            }
            var common = CommonHelper.GetValues(HttpContext);
            common.Branch = bcode ?? string.Empty;
            var data = _dashboardService.GetTotalStock(common, fromDate, toDate);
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
