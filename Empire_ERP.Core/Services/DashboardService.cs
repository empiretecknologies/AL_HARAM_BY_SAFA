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

        public MyHttpResponseMessage GetBankPosition(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetBankPosition(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetCashPosition(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetCashPosition(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetReceivables(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetReceivables(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetPayables(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetPayables(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetInventory(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetInventory(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetSaleOrders(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetSaleOrders(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetTotalSales(Common common, string fromDate, string toDate, string duration)
        {
            return _dashboardRepository.GetTotalSales(common, fromDate, toDate, duration);
        }

        public MyHttpResponseMessage GetSalesByCategory(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetSalesByCategory(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetDailyReceived(Common common, string fromDate, string toDate, string duration)
        {
            return _dashboardRepository.GetDailyReceived(common, fromDate, toDate, duration);
        }

        public MyHttpResponseMessage GetBuyerReceivables(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetBuyerReceivables(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetVendorPayables(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetVendorPayables(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetPendingSaleOrders(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetPendingSaleOrders(common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetBranchWiseExpenditure(Common common, string fromDate, string toDate)
        {
            return _dashboardRepository.GetBranchWiseExpenditure(common, fromDate, toDate);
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
