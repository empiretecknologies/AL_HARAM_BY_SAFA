namespace Empire_ERP.Core.Entities
{
    public class DashboardViewModel
    {
        public string? DateRange { get; set; }
        public string? LastUpdated { get; set; }
        public string? SelectedDuration { get; set; }
        public List<DashboardDurationOption> Durations { get; set; } = new List<DashboardDurationOption>();
        public List<DashboardKpi> Kpis { get; set; } = new List<DashboardKpi>();
        public List<DashboardChartPoint> DailySales { get; set; } = new List<DashboardChartPoint>();
        public List<DashboardChartPoint> SalesByCategory { get; set; } = new List<DashboardChartPoint>();
        public decimal TotalSales { get; set; }
        public List<DashboardChartPoint> DailyReceived { get; set; } = new List<DashboardChartPoint>();
        public List<DashboardPartyRow> BuyerReceivables { get; set; } = new List<DashboardPartyRow>();
        public List<DashboardPartyRow> VendorPayables { get; set; } = new List<DashboardPartyRow>();
        public List<DashboardSaleOrderRow> PendingSaleOrders { get; set; } = new List<DashboardSaleOrderRow>();
        public List<DashboardContractRow> Contracts { get; set; } = new List<DashboardContractRow>();
        public List<DashboardChartPoint> ContractsResult { get; set; } = new List<DashboardChartPoint>();
        public string? TotalProfit { get; set; }
        public string? TotalLoss { get; set; }
        public List<DashboardQuickLink> QuickLinks { get; set; } = new List<DashboardQuickLink>();
    }

    public class DashboardDurationOption
    {
        public string? Key { get; set; }
        public string? Text { get; set; }
    }

    public class DashboardKpi
    {
        public string? Key { get; set; }
        public string? Title { get; set; }
        public string? Value { get; set; }
        public decimal RawValue { get; set; }
        public string? Caption { get; set; }
        public string? Icon { get; set; }
        public string? Css { get; set; }
        public string? Format { get; set; }
        public string? PctMode { get; set; }
    }

    public class DashboardChartPoint
    {
        public string? Label { get; set; }
        public decimal Value { get; set; }
        public decimal Trend { get; set; }
        public string? Color { get; set; }
    }

    public class DashboardPartyRow
    {
        public string? Name { get; set; }
        public string? Outstanding { get; set; }
        public string? DueDate { get; set; }
        public string? Status { get; set; }
    }

    public class DashboardSaleOrderRow
    {
        public string? OrderNo { get; set; }
        public string? Buyer { get; set; }
        public string? Date { get; set; }
        public string? Qty { get; set; }
        public string? Status { get; set; }
    }

    public class DashboardContractRow
    {
        public string? Company { get; set; }
        public string? ContractNo { get; set; }
        public string? ContractValue { get; set; }
        public string? Realized { get; set; }
        public string? ProfitLoss { get; set; }
        public bool IsProfit { get; set; }
    }

    public class DashboardQuickLink
    {
        public string? Title { get; set; }
        public string? Icon { get; set; }
    }
}
