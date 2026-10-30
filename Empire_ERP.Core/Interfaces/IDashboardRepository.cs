using Empire_ERP.Core.Entities;

namespace Empire_ERP.Core.Interfaces
{
    public interface IDashboardRepository
    {
        MyHttpResponseMessage GetDashboard(Common common, string duration);
        MyHttpResponseMessage GetBankPosition(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetCashPosition(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetReceivables(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetPayables(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetInventory(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetSaleOrders(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetTotalSales(Common common, string fromDate, string toDate, string duration);
        MyHttpResponseMessage GetSalesByCategory(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetDailyReceived(Common common, string fromDate, string toDate, string duration);
        MyHttpResponseMessage GetBuyerReceivables(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetVendorPayables(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetPendingSaleOrders(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetBranchWiseExpenditure(Common common, string fromDate, string toDate);
        MyHttpResponseMessage GetContractualAccounting(Common common, string fromDate, string toDate, string duration);
        MyHttpResponseMessage GetContractsResult(Common common, string fromDate, string toDate);
    }
}
