using Empire_ERP.Core.Entities;
using Empire_ERP.Core.Interfaces;

namespace Empire_ERP.Core.Services
{
    public class DashboardService : IDashboardService
    {
        public IDashboardRepository _dashboardRepository { get; set; }
        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public MyHttpResponseMessage GetDashboard(Common common, string duration)
        {
            return _dashboardRepository.GetDashboard(common, duration);
        }

        public MyHttpResponseMessage GetTotalSalesKpi(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetTotalSalesKpi(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetCashSales(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetCashSales(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetCardSales(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetCardSales(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetTotalBills(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetTotalBills(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetShopWiseSales(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetShopWiseSales(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetSalesTrend(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetSalesTrend(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetCategoryWiseSales(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetCategoryWiseSales(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetTopPerformingShops(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetTopPerformingShops(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetLowestPerformingShops(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetLowestPerformingShops(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetPaymentMethodAnalysis(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetPaymentMethodAnalysis(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetShopWiseCustomerCount(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetShopWiseCustomerCount(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetShopWiseReturnCount(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetShopWiseReturnCount(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetAverageBillValue(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetAverageBillValue(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetSizeWiseStock(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetSizeWiseStock(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetColorWiseStock(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetColorWiseStock(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetCategoryWiseStock(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetCategoryWiseStock(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetLowStockAlerts(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetLowStockAlerts(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetTopSellingItems(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetTopSellingItems(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetStockByShop(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetStockByShop(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetTotalStock(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetTotalStock(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetPendingSaleOrders(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetPendingSaleOrders(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetContractualAccounting(Common common, string fromDate, string toDate, string duration)
        {
            return _dashboardRepository.GetContractualAccounting(common, fromDate, toDate, duration);
        }

        public MyHttpResponseMessage GetContractsResult(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetContractsResult(common, fromDate, toDate);
        }
    }
}
