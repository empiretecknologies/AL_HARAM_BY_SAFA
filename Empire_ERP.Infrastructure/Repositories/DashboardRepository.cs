using Empire_ERP.Core.Entities;
using Empire_ERP.Core.Interfaces;
using Empire_ERP.Core.Services;
using Microsoft.Data.SqlClient;

namespace Empire_ERP.Infrastructure.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        public MyHttpResponseMessage GetDashboard(Common common, string duration)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var selectedDuration = NormalizeDuration(duration);
                var now = Convert.ToDateTime(CommonService.GetDateTime("Pakistan Standard Time"));
                var model = new DashboardViewModel
                {
                    SelectedDuration = selectedDuration,
                    Durations = GetDurationOptions(),
                    DateRange = BuildDateRange(selectedDuration, now),
                    LastUpdated = now.ToString("dd MMM yyyy hh:mm tt"),
                    Kpis = new List<DashboardKpi>
                    {
                        new DashboardKpi { Key = "bank", Title = "Bank Position", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "In Banks", Icon = "fa-solid fa-building-columns", Css = "kpi-blue" },
                        new DashboardKpi { Key = "cash", Title = "Cash Position", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "In Hand", Icon = "fa-solid fa-money-bill-1", Css = "kpi-teal" },
                        new DashboardKpi { Key = "receivables", Title = "Receivables", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "Outstanding", Icon = "fa-solid fa-users", Css = "kpi-violet" },
                        new DashboardKpi { Key = "payables", Title = "Payables", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "Outstanding", Icon = "fa-solid fa-file-invoice", Css = "kpi-navy" },
                        new DashboardKpi { Key = "inventory", Title = "Inventory", Value = "0 kg", RawValue = 0, Format = "kg", Caption = "Total Stock", Icon = "fa-solid fa-box", Css = "kpi-blue" },
                        new DashboardKpi { Key = "creditInvoice", Title = "Credit Invoice", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "Invoices", Icon = "fa-solid fa-file-invoice-dollar", Css = "kpi-violet" }
                    },
                    DailySales = new List<DashboardChartPoint>(),
                    TotalSales = 0,
                    SalesByCategory = new List<DashboardChartPoint>(),
                    DailyReceived = new List<DashboardChartPoint>(),
                    BuyerReceivables = new List<DashboardPartyRow>(),
                    VendorPayables = new List<DashboardPartyRow>(),
                    PendingSaleOrders = new List<DashboardSaleOrderRow>(),
                    Contracts = new List<DashboardContractRow>
                    {
                        new DashboardContractRow { Company = "Al-Noor Foods", ContractNo = "CN-001", ContractValue = "Rs. 15,000,000", Realized = "Rs. 12,500,000", ProfitLoss = "Rs. 2,500,000 (Profit)", IsProfit = true },
                        new DashboardContractRow { Company = "United Rice Mills", ContractNo = "CN-002", ContractValue = "Rs. 10,000,000", Realized = "Rs. 8,200,000", ProfitLoss = "Rs. 1,800,000 (Profit)", IsProfit = true },
                        new DashboardContractRow { Company = "Global Traders", ContractNo = "CN-003", ContractValue = "Rs. 8,500,000", Realized = "Rs. 7,900,000", ProfitLoss = "Rs. 600,000 (Profit)", IsProfit = true },
                        new DashboardContractRow { Company = "Skyline Exports", ContractNo = "CN-004", ContractValue = "Rs. 12,000,000", Realized = "Rs. 10,800,000", ProfitLoss = "Rs. 1,200,000 (Profit)", IsProfit = true },
                        new DashboardContractRow { Company = "Metro Distributors", ContractNo = "CN-005", ContractValue = "Rs. 6,000,000", Realized = "Rs. 7,200,000", ProfitLoss = "Rs. 1,200,000 (Loss)", IsProfit = false }
                    },
                    ContractsResult = new List<DashboardChartPoint>(),
                    TotalProfit = "Rs. 0",
                    TotalLoss = "Rs. 0",
                    QuickLinks = new List<DashboardQuickLink>
                    {
                        new DashboardQuickLink { Title = "Godown Wise Inventory", Icon = "fa-solid fa-warehouse" },
                        new DashboardQuickLink { Title = "Buyer Receivables Detail", Icon = "fa-solid fa-users" },
                        new DashboardQuickLink { Title = "Vendor Payables Detail", Icon = "fa-solid fa-user-tie" },
                        new DashboardQuickLink { Title = "Daily Sales Report", Icon = "fa-solid fa-chart-column" },
                        new DashboardQuickLink { Title = "Received Amounts Report", Icon = "fa-solid fa-building-columns" },
                        new DashboardQuickLink { Title = "Contractual Accounting Report", Icon = "fa-solid fa-file-lines" },
                        new DashboardQuickLink { Title = "Stock Available for Sale", Icon = "fa-solid fa-box" }
                    }
                };

                response.data = model;
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                string _catchMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    _catchMessage += "<br/>" + ex.InnerException.Message;
                }
                response.msg = _catchMessage;
                response.msgType = 2;
            }
            return response;
        }

        public MyHttpResponseMessage GetBankPosition(Common common, string fromDate, string toDate)
        {
            return GetDashboardAmount(145, common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetCashPosition(Common common, string fromDate, string toDate)
        {
            return GetDashboardAmount(146, common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetReceivables(Common common, string fromDate, string toDate)
        {
            return GetDashboardAmount(147, common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetPayables(Common common, string fromDate, string toDate)
        {
            return GetDashboardAmount(148, common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetInventory(Common common, string fromDate, string toDate)
        {
            return GetDashboardAmount(149, common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetSaleOrders(Common common, string fromDate, string toDate)
        {
            return GetDashboardAmount(150, common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetTotalSales(Common common, string fromDate, string toDate, string duration)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var selectedDuration = NormalizeDuration(duration);
                DateTime.TryParse(fromDate, out DateTime from);
                DateTime.TryParse(toDate, out DateTime to);
                if (to == DateTime.MinValue)
                {
                    to = DateTime.Today;
                }
                if (from == DateTime.MinValue)
                {
                    from = to;
                }
                from = from.Date;
                to = to.Date;

                var rawRows = new List<(DateTime Date, decimal Amount)>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 151,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader["V_DATE"] == DBNull.Value)
                        {
                            continue;
                        }
                        DateTime vDate = Convert.ToDateTime(reader["V_DATE"]).Date;
                        decimal netAmt = reader["NET_AMOUNT"] == DBNull.Value
                            ? 0
                            : Convert.ToDecimal(reader["NET_AMOUNT"]);
                        rawRows.Add((vDate, netAmt));
                    }
                    reader.Close();
                }

                var points = AggregateTimeBuckets(rawRows, selectedDuration, from, to);
                decimal total = points.Sum(p => p.Value);

                response.data = new
                {
                    points = points,
                    total = total
                };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                string _catchMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    _catchMessage += "<br/>" + ex.InnerException.Message;
                }
                response.msg = _catchMessage;
                response.msgType = 2;
            }
            return response;
        }

        public MyHttpResponseMessage GetDailyReceived(Common common, string fromDate, string toDate, string duration)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var selectedDuration = NormalizeDuration(duration);
                DateTime.TryParse(fromDate, out DateTime from);
                DateTime.TryParse(toDate, out DateTime to);
                if (to == DateTime.MinValue)
                {
                    to = DateTime.Today;
                }
                if (from == DateTime.MinValue)
                {
                    from = to;
                }
                from = from.Date;
                to = to.Date;

                var rawRows = new List<(DateTime Date, decimal Amount)>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 153,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader["VOUCHER_DATE"] == DBNull.Value)
                        {
                            continue;
                        }
                        DateTime vDate = Convert.ToDateTime(reader["VOUCHER_DATE"]).Date;
                        decimal balance = reader["BALANCE"] == DBNull.Value
                            ? 0
                            : Convert.ToDecimal(reader["BALANCE"]);
                        rawRows.Add((vDate, balance));
                    }
                    reader.Close();
                }

                var points = AggregateTimeBuckets(rawRows, selectedDuration, from, to);

                response.data = new
                {
                    points = points
                };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                string _catchMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    _catchMessage += "<br/>" + ex.InnerException.Message;
                }
                response.msg = _catchMessage;
                response.msgType = 2;
            }
            return response;
        }

        public MyHttpResponseMessage GetBuyerReceivables(Common common, string fromDate, string toDate)
        {
            return GetDashboardDynamicGrid(154, common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetVendorPayables(Common common, string fromDate, string toDate)
        {
            return GetDashboardDynamicGrid(155, common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetPendingSaleOrders(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var totalsByBranch = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC SUMMARY_POS 156,'{fromDate}','{toDate}','{common.Branch}','{common.Period}','','','','','','','','','','B','',''";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        string branchName = reader["BRANCH_NAME"] == DBNull.Value
                            ? ""
                            : Convert.ToString(reader["BRANCH_NAME"]) ?? "";
                        if (string.IsNullOrWhiteSpace(branchName))
                        {
                            continue;
                        }
                        decimal sale = reader["TOTAL_SALE"] == DBNull.Value
                            ? 0
                            : Convert.ToDecimal(reader["TOTAL_SALE"]);
                        if (totalsByBranch.ContainsKey(branchName))
                        {
                            totalsByBranch[branchName] += sale;
                        }
                        else
                        {
                            totalsByBranch[branchName] = sale;
                        }
                    }
                    reader.Close();
                }

                var columns = new List<string> { "BRANCH_NAME", "AMOUNT" };
                var rows = totalsByBranch
                    .OrderByDescending(x => x.Value)
                    .Select(x => new[]
                    {
                        x.Key,
                        FormatDynamicCell(x.Value, typeof(decimal), "AMOUNT")
                    })
                    .ToList();

                response.data = new
                {
                    columns = columns,
                    rows = rows
                };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                string _catchMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    _catchMessage += "<br/>" + ex.InnerException.Message;
                }
                response.msg = _catchMessage;
                response.msgType = 2;
            }
            return response;
        }

        public MyHttpResponseMessage GetBranchWiseExpenditure(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var totalsByBranch = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 157,'{fromDate}','{toDate}','{common.Branch}',{common.Period}";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        string branchName = reader["B_NAME"] == DBNull.Value
                            ? ""
                            : Convert.ToString(reader["B_NAME"]) ?? "";
                        if (string.IsNullOrWhiteSpace(branchName))
                        {
                            continue;
                        }
                        decimal amount = reader["AMOUNT"] == DBNull.Value
                            ? 0
                            : Convert.ToDecimal(reader["AMOUNT"]);
                        if (totalsByBranch.ContainsKey(branchName))
                        {
                            totalsByBranch[branchName] += amount;
                        }
                        else
                        {
                            totalsByBranch[branchName] = amount;
                        }
                    }
                    reader.Close();
                }

                var columns = new List<string> { "BRANCH_NAME", "AMOUNT" };
                var rows = totalsByBranch
                    .OrderByDescending(x => x.Value)
                    .Select(x => new[]
                    {
                        x.Key,
                        FormatDynamicCell(x.Value, typeof(decimal), "AMOUNT")
                    })
                    .ToList();

                response.data = new
                {
                    columns = columns,
                    rows = rows
                };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                string _catchMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    _catchMessage += "<br/>" + ex.InnerException.Message;
                }
                response.msg = _catchMessage;
                response.msgType = 2;
            }
            return response;
        }

        public MyHttpResponseMessage GetContractualAccounting(Common common, string fromDate, string toDate, string duration)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var columns = new List<string>
                {
                    "Month", "Total_Qty", "TOTAL_R_PRICE", "TOTAL_DISC", "TOTAL_PRICE",
                    "TOTAL_WS_PRICE", "STKT_WS_PRICE", "TOTAL_EXP", "FACTORY_TRANSFER",
                    "CASH_SALE", "BANK_W_CH", "NET_PROFIT1", "TOTAL_COST", "NET_PROFIT2"
                };
                var rawRows = new List<(string Month, decimal Qty, decimal RPrice, decimal Disc, decimal Price,
                    decimal WsPrice, decimal Stkt, decimal Exp, decimal Factory, decimal Cash, decimal Bank,
                    decimal Profit1, decimal Cost, decimal Profit2)>();

                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC SUMMARY_POS 158,'{fromDate}','{toDate}','{common.Branch}','{common.Period}','','','','','','','','','','B','',''";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        string month = reader["Month"] == DBNull.Value ? "" : Convert.ToString(reader["Month"]) ?? "";
                        rawRows.Add((
                            month,
                            reader["Total_Qty"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["Total_Qty"]),
                            reader["TOTAL_R_PRICE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TOTAL_R_PRICE"]),
                            reader["TOTAL_DISC"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TOTAL_DISC"]),
                            reader["TOTAL_PRICE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TOTAL_PRICE"]),
                            reader["TOTAL_WS_PRICE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TOTAL_WS_PRICE"]),
                            reader["STKT_WS_PRICE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["STKT_WS_PRICE"]),
                            reader["TOTAL_EXP"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TOTAL_EXP"]),
                            reader["FACTORY_TRANSFER"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["FACTORY_TRANSFER"]),
                            reader["CASH_SALE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["CASH_SALE"]),
                            reader["BANK_W_CH"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["BANK_W_CH"]),
                            reader["NET_PROFIT1"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["NET_PROFIT1"]),
                            reader["TOTAL_COST"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TOTAL_COST"]),
                            reader["NET_PROFIT2"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["NET_PROFIT2"])
                        ));
                    }
                    reader.Close();
                }

                var selectedDuration = NormalizeDuration(duration);
                int monthCount = GetShopPerfMonthCount(selectedDuration);
                DateTime referenceDate = DateTime.Today;
                if (DateTime.TryParse(toDate, out DateTime parsedTo) && parsedTo != DateTime.MinValue)
                {
                    referenceDate = parsedTo.Date;
                }
                var allowedMonths = BuildAllowedShopPerfMonths(referenceDate, monthCount);

                var filtered = rawRows.Where(r =>
                {
                    if (!TryParseShopPerfMonth(r.Month, out DateTime monthDate))
                    {
                        return false;
                    }
                    return allowedMonths.Contains($"{monthDate.Year:D4}-{monthDate.Month:D2}");
                }).ToList();

                decimal totalQty = 0, totalRPrice = 0, totalDisc = 0, totalPrice = 0, totalWsPrice = 0;
                decimal stktWsPrice = 0, totalExp = 0, factoryTransfer = 0, cashSale = 0, bankWCh = 0;
                decimal netProfit1 = 0, totalCost = 0, netProfit2 = 0;
                var rows = new List<string[]>();

                foreach (var r in filtered)
                {
                    totalQty += r.Qty;
                    totalRPrice += r.RPrice;
                    totalDisc += r.Disc;
                    totalPrice += r.Price;
                    totalWsPrice += r.WsPrice;
                    stktWsPrice += r.Stkt;
                    totalExp += r.Exp;
                    factoryTransfer += r.Factory;
                    cashSale += r.Cash;
                    bankWCh += r.Bank;
                    netProfit1 += r.Profit1;
                    totalCost += r.Cost;
                    netProfit2 += r.Profit2;

                    rows.Add(new[]
                    {
                        r.Month,
                        FormatShopPerfNumber(r.Qty),
                        FormatShopPerfNumber(r.RPrice),
                        FormatShopPerfNumber(r.Disc),
                        FormatShopPerfNumber(r.Price),
                        FormatShopPerfNumber(r.WsPrice),
                        FormatShopPerfNumber(r.Stkt),
                        FormatShopPerfNumber(r.Exp),
                        FormatShopPerfNumber(r.Factory),
                        FormatShopPerfNumber(r.Cash),
                        FormatShopPerfNumber(r.Bank),
                        FormatShopPerfNumber(r.Profit1),
                        FormatShopPerfNumber(r.Cost),
                        FormatShopPerfNumber(r.Profit2)
                    });
                }

                var totalRow = new[]
                {
                    "Total",
                    FormatShopPerfNumber(totalQty),
                    FormatShopPerfNumber(totalRPrice),
                    FormatShopPerfNumber(totalDisc),
                    FormatShopPerfNumber(totalPrice),
                    FormatShopPerfNumber(totalWsPrice),
                    FormatShopPerfNumber(stktWsPrice),
                    FormatShopPerfNumber(totalExp),
                    FormatShopPerfNumber(factoryTransfer),
                    FormatShopPerfNumber(cashSale),
                    FormatShopPerfNumber(bankWCh),
                    FormatShopPerfNumber(netProfit1),
                    FormatShopPerfNumber(totalCost),
                    FormatShopPerfNumber(netProfit2)
                };

                response.data = new
                {
                    columns = columns,
                    rows = rows,
                    totalRow = totalRow
                };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                string _catchMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    _catchMessage += "<br/>" + ex.InnerException.Message;
                }
                response.msg = _catchMessage;
                response.msgType = 2;
            }
            return response;
        }

        private static int GetShopPerfMonthCount(string duration)
        {
            return duration switch
            {
                "Last3Months" => 3,
                "Last6Months" => 6,
                _ => 1
            };
        }

        private static HashSet<string> BuildAllowedShopPerfMonths(DateTime referenceDate, int monthCount)
        {
            var allowed = new HashSet<string>(StringComparer.Ordinal);
            var cursor = new DateTime(referenceDate.Year, referenceDate.Month, 1);
            for (int i = 0; i < monthCount; i++)
            {
                var m = cursor.AddMonths(-i);
                allowed.Add($"{m.Year:D4}-{m.Month:D2}");
            }
            return allowed;
        }

        private static bool TryParseShopPerfMonth(string month, out DateTime monthDate)
        {
            monthDate = default;
            if (string.IsNullOrWhiteSpace(month))
            {
                return false;
            }
            return DateTime.TryParseExact(
                month.Trim(),
                "MMM-yy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out monthDate);
        }

        private static string FormatShopPerfNumber(decimal n)
        {
            if (n < 0)
            {
                return "(" + Math.Abs(n).ToString("N0") + ")";
            }
            return n.ToString("N0");
        }

        public MyHttpResponseMessage GetContractsResult(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                long profitContracts = 0;
                long lossContracts = 0;
                long totalContracts = 0;
                decimal totalProfit = 0;
                decimal totalLoss = 0;

                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 217,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        profitContracts = reader["PROFIT_CONTRACTS"] == DBNull.Value
                            ? 0
                            : Convert.ToInt64(Math.Round(Convert.ToDecimal(reader["PROFIT_CONTRACTS"]), 0, MidpointRounding.AwayFromZero));
                        lossContracts = reader["LOSS_CONTRACTS"] == DBNull.Value
                            ? 0
                            : Convert.ToInt64(Math.Round(Convert.ToDecimal(reader["LOSS_CONTRACTS"]), 0, MidpointRounding.AwayFromZero));
                        totalContracts = reader["TOTAL_CONTRACTS"] == DBNull.Value
                            ? 0
                            : Convert.ToInt64(Math.Round(Convert.ToDecimal(reader["TOTAL_CONTRACTS"]), 0, MidpointRounding.AwayFromZero));
                        totalProfit = reader["TOTAL_PROFIT"] == DBNull.Value
                            ? 0
                            : Math.Round(Convert.ToDecimal(reader["TOTAL_PROFIT"]), 0, MidpointRounding.AwayFromZero);
                        totalLoss = reader["TOTAL_LOSS"] == DBNull.Value
                            ? 0
                            : Math.Round(Convert.ToDecimal(reader["TOTAL_LOSS"]), 0, MidpointRounding.AwayFromZero);
                    }
                    reader.Close();
                }

                response.data = new
                {
                    profitContracts = profitContracts,
                    lossContracts = lossContracts,
                    totalContracts = totalContracts,
                    totalProfit = totalProfit,
                    totalLoss = totalLoss
                };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                string _catchMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    _catchMessage += "<br/>" + ex.InnerException.Message;
                }
                response.msg = _catchMessage;
                response.msgType = 2;
            }
            return response;
        }

        private MyHttpResponseMessage GetDashboardDynamicGrid(int reportNo, Common common, string fromDate, string toDate)
        {
            return GetDynamicGrid(
                $"EXEC DASHBOARD {reportNo},'{fromDate}','{toDate}','{common.Branch}','{common.Period}'");
        }

        private MyHttpResponseMessage GetDynamicGrid(string query)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var columns = new List<string>();
                var rows = new List<string[]>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        columns.Add(reader.GetName(i));
                    }
                    while (reader.Read())
                    {
                        var cells = new string[reader.FieldCount];
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            cells[i] = FormatDynamicCell(reader.GetValue(i), reader.GetFieldType(i), columns[i]);
                        }
                        rows.Add(cells);
                    }
                    reader.Close();
                }

                response.data = new
                {
                    columns = columns,
                    rows = rows
                };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                string _catchMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    _catchMessage += "<br/>" + ex.InnerException.Message;
                }
                response.msg = _catchMessage;
                response.msgType = 2;
            }
            return response;
        }

        private static string FormatDynamicCell(object value, Type? fieldType, string columnName)
        {
            if (value == null || value == DBNull.Value)
            {
                return "";
            }

            var name = (columnName ?? "").ToUpperInvariant();
            bool isMoney = name.Contains("AMT") || name.Contains("AMOUNT") || name.Contains("OUTSTANDING")
                || name.Contains("BALANCE") || name.Contains("DEBIT") || name.Contains("CREDIT") || name.Contains("PROFIT");

            if (fieldType == typeof(DateTime) || value is DateTime)
            {
                return Convert.ToDateTime(value).ToString("dd MMM yyyy");
            }

            if (value is decimal || value is double || value is float || value is long || value is int || value is short || value is byte)
            {
                decimal n = Convert.ToDecimal(value);
                if (name.Contains("PROFIT"))
                {
                    if (n < 0)
                    {
                        return "Rs. (" + Math.Abs(n).ToString("N0") + ") Loss";
                    }
                    return "Rs. " + n.ToString("N0") + " Profit";
                }
                string num;
                if (n < 0)
                {
                    num = "(" + Math.Abs(n).ToString("N0") + ")";
                }
                else
                {
                    num = n.ToString("N0");
                }
                return isMoney ? ("Rs. " + num) : num;
            }

            return Convert.ToString(value) ?? "";
        }

        private static List<DashboardChartPoint> AggregateTimeBuckets(
            List<(DateTime Date, decimal Amount)> rawRows,
            string duration,
            DateTime from,
            DateTime to)
        {
            var buckets = new List<(string Label, DateTime Start, DateTime End)>();

            if (duration == "Last6Months" || duration == "Last3Months")
            {
                int monthCount = duration == "Last6Months" ? 6 : 3;
                DateTime endMonth = new DateTime(to.Year, to.Month, 1);
                for (int i = monthCount - 1; i >= 0; i--)
                {
                    DateTime start = endMonth.AddMonths(-i);
                    DateTime end = start.AddMonths(1).AddDays(-1);
                    buckets.Add((start.ToString("MMM yyyy"), start, end));
                }
            }
            else if (duration == "Month")
            {
                for (int i = 3; i >= 0; i--)
                {
                    DateTime end = to.AddDays(-7 * i);
                    DateTime start = end.AddDays(-6);
                    buckets.Add((start.ToString("dd MMM"), start, end));
                }
            }
            else if (duration == "Week")
            {
                for (int i = 6; i >= 0; i--)
                {
                    DateTime day = to.AddDays(-i);
                    buckets.Add((day.ToString("dd MMM"), day, day));
                }
            }
            else
            {
                // Today (or unknown): single day bucket
                buckets.Add((to.ToString("dd MMM"), to, to));
            }

            var points = new List<DashboardChartPoint>();
            decimal? previousValue = null;
            foreach (var bucket in buckets)
            {
                decimal sum = rawRows
                    .Where(r => r.Date >= bucket.Start && r.Date <= bucket.End)
                    .Sum(r => r.Amount);
                decimal trend = previousValue ?? sum;
                points.Add(new DashboardChartPoint
                {
                    Label = bucket.Label,
                    Value = sum,
                    Trend = trend
                });
                previousValue = sum;
            }
            return points;
        }

        public MyHttpResponseMessage GetSalesByCategory(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var colors = new[] { "#055a87", "#04003b", "#7f76ff", "#6fa8c7", "#d2e1e9", "#055a87", "#7f76ff", "#6fa8c7" };
                var rows = new List<(string Name, decimal NetAmt, decimal Percentage)>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 152,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        string name = reader["CATEGORY"] == DBNull.Value ? "" : Convert.ToString(reader["CATEGORY"]) ?? "";
                        decimal netAmt = reader["NET_AMT"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["NET_AMT"]);
                        decimal percentage = reader["PERCENTAGE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["PERCENTAGE"]);
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            continue;
                        }
                        rows.Add((name, netAmt, percentage));
                    }
                    reader.Close();
                }

                var ordered = rows.OrderByDescending(r => r.NetAmt).ToList();
                decimal total = ordered.Sum(r => r.NetAmt);
                var items = new List<DashboardChartPoint>();
                for (int i = 0; i < ordered.Count; i++)
                {
                    items.Add(new DashboardChartPoint
                    {
                        Label = ordered[i].Name,
                        Value = ordered[i].Percentage,
                        Trend = ordered[i].NetAmt,
                        Color = colors[i % colors.Length]
                    });
                }

                response.data = new
                {
                    items = items,
                    total = total
                };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                string _catchMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    _catchMessage += "<br/>" + ex.InnerException.Message;
                }
                response.msg = _catchMessage;
                response.msgType = 2;
            }
            return response;
        }

        private MyHttpResponseMessage GetDashboardAmount(int reportNo, Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                decimal amount = 0;
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD {reportNo},'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        amount = reader["BALANCE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["BALANCE"]);
                    }
                    reader.Close();
                }

                response.data = new
                {
                    value = amount,
                    display = "Rs. " + amount.ToString("N0")
                };
                response.msg = "";
                response.msgType = 1;
            }
            catch (Exception ex)
            {
                string _catchMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    _catchMessage += "<br/>" + ex.InnerException.Message;
                }
                response.msg = _catchMessage;
                response.msgType = 2;
            }
            return response;
        }

        private static string NormalizeDuration(string? duration)
        {
            return duration switch
            {
                "Today" or "Week" or "Month" or "Last3Months" or "Last6Months" => duration,
                _ => "Month"
            };
        }

        private static List<DashboardDurationOption> GetDurationOptions()
        {
            return new List<DashboardDurationOption>
            {
                new DashboardDurationOption { Key = "Today", Text = "Today" },
                new DashboardDurationOption { Key = "Week", Text = "Week" },
                new DashboardDurationOption { Key = "Month", Text = "Month" },
                new DashboardDurationOption { Key = "Last3Months", Text = "Last 3 Months" },
                new DashboardDurationOption { Key = "Last6Months", Text = "Last 6 Months" }
            };
        }

        private static string BuildDateRange(string duration, DateTime now)
        {
            DateTime start = duration switch
            {
                "Today" => now.Date,
                "Week" => now.Date.AddDays(-6),
                "Month" => now.Date.AddMonths(-1).AddDays(1),
                "Last3Months" => now.Date.AddMonths(-3).AddDays(1),
                "Last6Months" => now.Date.AddMonths(-6).AddDays(1),
                _ => now.Date.AddMonths(-1).AddDays(1)
            };
            return $"{start:dd MMM yyyy} - {now:dd MMM yyyy}";
        }
    }
}
