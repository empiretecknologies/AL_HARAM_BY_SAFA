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
                        new DashboardKpi { Key = "totalSales", Title = "Total Sales", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "vs previous period", PctMode = "trend", Icon = "fa-solid fa-cart-shopping", Css = "kpi-blue" },
                        new DashboardKpi { Key = "cashSales", Title = "Cash Sales", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "of total sales", PctMode = "share", Icon = "fa-solid fa-money-bill-wave", Css = "kpi-teal" },
                        new DashboardKpi { Key = "cardSales", Title = "Card Sales", Value = "Rs. 0", RawValue = 0, Format = "rs", Caption = "of total sales", PctMode = "share", Icon = "fa-solid fa-credit-card", Css = "kpi-violet" },
                        new DashboardKpi { Key = "totalBills", Title = "Total Bills / Customers", Value = "0", RawValue = 0, Format = "int", Caption = "vs previous period", PctMode = "trend", Icon = "fa-solid fa-users", Css = "kpi-orange" }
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

        public MyHttpResponseMessage GetTotalSalesKpi(Common common, string fromDate, string toDate)
        {
            return GetDashboardKpiAmount(145, common, fromDate, toDate, "TOTAL_SALES", "SALES_PERCENTAGE", "rs");
        }

        public MyHttpResponseMessage GetCashSales(Common common, string fromDate, string toDate)
        {
            return GetDashboardKpiAmount(146, common, fromDate, toDate, "TOTAL_CASH", "CASH_PERCENTAGE", "rs");
        }

        public MyHttpResponseMessage GetCardSales(Common common, string fromDate, string toDate)
        {
            return GetDashboardKpiAmount(147, common, fromDate, toDate, "TOTAL_BANK", "BANK_PERCENTAGE", "rs");
        }

        public MyHttpResponseMessage GetTotalBills(Common common, string fromDate, string toDate)
        {
            return GetDashboardKpiAmount(148, common, fromDate, toDate, "TOTAL_BILLS", "BILL_PERCENTAGE", "int");
        }

        public MyHttpResponseMessage GetShopWiseSales(Common common, string fromDate, string toDate)
        {
            return GetDashboardLabelValueItems(149, common, fromDate, toDate, "BRANCH_NAME", "TOTAL_SALES");
        }

        public MyHttpResponseMessage GetSalesTrend(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var items = new List<object>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 150,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader["SALES_DATE"] == DBNull.Value)
                        {
                            continue;
                        }
                        DateTime salesDate = Convert.ToDateTime(reader["SALES_DATE"]);
                        decimal value = reader["TOTAL_SALES"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TOTAL_SALES"]);
                        items.Add(new
                        {
                            label = salesDate.ToString("dd MMM"),
                            value = value
                        });
                    }
                    reader.Close();
                }

                response.data = new { items = items };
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

        public MyHttpResponseMessage GetCategoryWiseSales(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var items = new List<object>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 151,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        string label = reader["CATEGORY"] == DBNull.Value ? "" : Convert.ToString(reader["CATEGORY"]) ?? "";
                        decimal percentage = reader["CATEGORY_WISE_PERSOTAGE"] == DBNull.Value
                            ? 0
                            : Convert.ToDecimal(reader["CATEGORY_WISE_PERSOTAGE"]);
                        if (string.IsNullOrWhiteSpace(label))
                        {
                            continue;
                        }
                        items.Add(new
                        {
                            label = label.Trim(),
                            value = percentage,
                            percentage = percentage
                        });
                    }
                    reader.Close();
                }

                response.data = new { items = items };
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

        public MyHttpResponseMessage GetTopPerformingShops(Common common, string fromDate, string toDate)
        {
            return GetDashboardShopRankItems(152, common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetLowestPerformingShops(Common common, string fromDate, string toDate)
        {
            return GetDashboardShopRankItems(153, common, fromDate, toDate);
        }

        public MyHttpResponseMessage GetPaymentMethodAnalysis(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                decimal cashPct = 0;
                decimal cardPct = 0;
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 154,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        cashPct = reader["CASH_PERCENTAGE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["CASH_PERCENTAGE"]);
                        cardPct = reader["CARD_PERCENTAGE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["CARD_PERCENTAGE"]);
                    }
                    reader.Close();
                }

                response.data = new
                {
                    items = new[]
                    {
                        new { label = "Cash", value = cashPct },
                        new { label = "Card", value = cardPct }
                    }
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

        public MyHttpResponseMessage GetShopWiseCustomerCount(Common common, string fromDate, string toDate)
        {
            return GetDashboardLabelValueItems(155, common, fromDate, toDate, "BRANCH_NAME", "TOTAL_BILLS");
        }

        public MyHttpResponseMessage GetShopWiseReturnCount(Common common, string fromDate, string toDate)
        {
            return GetDashboardLabelValueItems(156, common, fromDate, toDate, "BRANCH_NAME", "TOTAL_RETURNS");
        }

        public MyHttpResponseMessage GetAverageBillValue(Common common, string fromDate, string toDate)
        {
            return GetDashboardLabelValueItems(157, common, fromDate, toDate, "BRANCH_NAME", "AVERAGE_BILL_VALUE");
        }

        public MyHttpResponseMessage GetSizeWiseStock(Common common, string fromDate, string toDate)
        {
            return GetDashboardLabelValueItems(158, common, fromDate, toDate, "SIZE", "BALANCE");
        }

        public MyHttpResponseMessage GetColorWiseStock(Common common, string fromDate, string toDate)
        {
            return GetDashboardLabelValueItems(159, common, fromDate, toDate, "COLOR", "PERCENTAGE");
        }

        public MyHttpResponseMessage GetCategoryWiseStock(Common common, string fromDate, string toDate)
        {
            return GetDashboardLabelValueItems(160, common, fromDate, toDate, "CATEGORY", "BALANCE");
        }

        public MyHttpResponseMessage GetLowStockAlerts(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var items = new List<object>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 161,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        string product = reader["ITEM_NAME"] == DBNull.Value ? "" : Convert.ToString(reader["ITEM_NAME"]) ?? "";
                        string shop = reader["SHOP_NAME"] == DBNull.Value ? "" : Convert.ToString(reader["SHOP_NAME"]) ?? "";
                        decimal balance = reader["BALANCE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["BALANCE"]);
                        if (string.IsNullOrWhiteSpace(product) && string.IsNullOrWhiteSpace(shop))
                        {
                            continue;
                        }
                        items.Add(new
                        {
                            product = product.Trim(),
                            shop = shop.Trim(),
                            value = balance
                        });
                    }
                    reader.Close();
                }

                response.data = new { items = items };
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

        public MyHttpResponseMessage GetTopSellingItems(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var items = new List<object>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 162,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        int sno = reader["SNO"] == DBNull.Value ? 0 : Convert.ToInt32(reader["SNO"]);
                        string name = reader["ITEM_NAME"] == DBNull.Value ? "" : Convert.ToString(reader["ITEM_NAME"]) ?? "";
                        decimal qty = reader["TOTAL_QTY"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TOTAL_QTY"]);
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            continue;
                        }
                        items.Add(new
                        {
                            sno = sno,
                            name = name.Trim(),
                            value = qty
                        });
                    }
                    reader.Close();
                }

                response.data = new { items = items };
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

        public MyHttpResponseMessage GetStockByShop(Common common, string fromDate, string toDate)
        {
            return GetDashboardLabelValueItems(163, common, fromDate, toDate, "BRANCH_NAME", "TOTAL_QTY");
        }

        public MyHttpResponseMessage GetTotalStock(Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                decimal totalQty = 0;
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD 164,'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        totalQty = reader["TOTAL_QTY"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TOTAL_QTY"]);
                    }
                    reader.Close();
                }

                response.data = new
                {
                    value = totalQty,
                    display = totalQty.ToString("N0")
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

        private MyHttpResponseMessage GetDashboardLabelValueItems(int reportNo, Common common, string fromDate, string toDate, string labelColumn, string valueColumn)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var items = new List<object>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD {reportNo},'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        string label = reader[labelColumn] == DBNull.Value ? "" : Convert.ToString(reader[labelColumn]) ?? "";
                        if (string.IsNullOrWhiteSpace(label))
                        {
                            continue;
                        }
                        decimal value = reader[valueColumn] == DBNull.Value ? 0 : Convert.ToDecimal(reader[valueColumn]);
                        items.Add(new
                        {
                            label = label.Trim(),
                            value = value
                        });
                    }
                    reader.Close();
                }

                response.data = new { items = items };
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

        private MyHttpResponseMessage GetDashboardShopRankItems(int reportNo, Common common, string fromDate, string toDate)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                var items = new List<object>();
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD {reportNo},'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        int sno = reader["SNO"] == DBNull.Value ? 0 : Convert.ToInt32(reader["SNO"]);
                        string name = reader["BRANCH_NAME"] == DBNull.Value ? "" : Convert.ToString(reader["BRANCH_NAME"]) ?? "";
                        decimal value = reader["TOTAL_SALES"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TOTAL_SALES"]);
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            continue;
                        }
                        items.Add(new
                        {
                            sno = sno,
                            name = name.Trim(),
                            value = value
                        });
                    }
                    reader.Close();
                }

                response.data = new { items = items };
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

        private MyHttpResponseMessage GetDashboardKpiAmount(int reportNo, Common common, string fromDate, string toDate, string valueColumn, string percentageColumn, string format)
        {
            MyHttpResponseMessage response = new MyHttpResponseMessage();
            try
            {
                decimal amount = 0;
                decimal percentage = 0;
                using (SqlConnection connection = new SqlConnection(new SQLService().getconnstring()))
                {
                    string query = $"EXEC DASHBOARD {reportNo},'{fromDate}','{toDate}','{common.Branch}','{common.Period}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandTimeout = 120;
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        amount = reader[valueColumn] == DBNull.Value ? 0 : Convert.ToDecimal(reader[valueColumn]);
                        percentage = reader[percentageColumn] == DBNull.Value ? 0 : Convert.ToDecimal(reader[percentageColumn]);
                    }
                    reader.Close();
                }

                string display = format == "int"
                    ? amount.ToString("N0")
                    : "Rs. " + amount.ToString("N0");

                response.data = new
                {
                    value = amount,
                    display = display,
                    percentage = percentage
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
                "Today" or "Week" or "Month" or "ThisMonth" or "Last3Months" or "Last6Months" => duration,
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
                new DashboardDurationOption { Key = "ThisMonth", Text = "This Month" },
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
                "ThisMonth" => new DateTime(now.Year, now.Month, 1),
                "Last3Months" => now.Date.AddMonths(-3).AddDays(1),
                "Last6Months" => now.Date.AddMonths(-6).AddDays(1),
                _ => now.Date.AddMonths(-1).AddDays(1)
            };
            return $"{start:dd MMM yyyy} - {now:dd MMM yyyy}";
        }
    }
}
