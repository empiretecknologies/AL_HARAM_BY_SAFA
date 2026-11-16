using Empire_ERP.Core.Entities;

namespace Empire_ERP.Core.Interfaces
{
    public interface IDashboardRepository
    {
        MyHttpResponseMessage GetDashboard(Common common, string duration);
        MyHttpResponseMessage GetTotalSalesKpi(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetCashSales(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetCardSales(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetTotalBills(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetShopWiseSales(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetSalesTrend(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetCategoryWiseSales(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetTopPerformingShops(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetLowestPerformingShops(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetPaymentMethodAnalysis(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetShopWiseCustomerCount(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetShopWiseReturnCount(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetAverageBillValue(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetSizeWiseStock(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetColorWiseStock(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetCategoryWiseStock(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetLowStockAlerts(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetTopSellingItems(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetStockByShop(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetTotalStock(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetPendingSaleOrders(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetContractualAccounting(Common common, string fromDate, string toDate, string duration);
        MyHttpResponseMessage GetContractsResult(Common common, string fromDate, string toDate);
    }
}
