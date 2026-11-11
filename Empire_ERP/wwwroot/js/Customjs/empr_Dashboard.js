var empr_Dashboard = {
    data: null,
    selectedBranch: null,

    init: function () {
        var raw = $('#emprDashboard').data('chart');
        if (!raw) {
            return;
        }
        empr_Dashboard.data = raw;
        empr_Dashboard.InitDurationDDL();
        empr_Dashboard.InitBranchDDL();
        empr_Dashboard.bindRefresh();
        empr_Dashboard.InitDailySales();
        empr_Dashboard.InitSalesByCategory();
        empr_Dashboard.InitDailyReceived();
        empr_Dashboard.InitContractsResult();
        empr_Dashboard.loadKpis();
        empr_Dashboard.loadTotalSales();
        empr_Dashboard.loadSalesByCategory();
        empr_Dashboard.loadDailyReceived();
        empr_Dashboard.loadContractsResult();
        empr_Dashboard.loadPartyGrid({
            dataKey: 'BuyerReceivables',
            url: '/Dashboard/GetBuyerReceivables',
            cardSelector: '.dash-card-buyer-receivables',
            tableSelector: '#dashBuyerReceivables',
            modalTableSelector: '#dashBuyerReceivablesAll',
            searchSelector: '#dashBuyerReceivablesSearch',
            viewAllSelector: '.dash-buyer-receivables-viewall',
            modalId: 'dashBuyerReceivablesModal',
            skipRowHighlight: true,
            includeBranch: true
        });
        empr_Dashboard.loadPartyGrid({
            dataKey: 'VendorPayables',
            url: '/Dashboard/GetVendorPayables',
            cardSelector: '.dash-card-vendor-payables',
            tableSelector: '#dashVendorPayables',
            modalTableSelector: '#dashVendorPayablesAll',
            searchSelector: '#dashVendorPayablesSearch',
            viewAllSelector: '.dash-vendor-payables-viewall',
            modalId: 'dashVendorPayablesModal',
            skipRowHighlight: true,
            includeBranch: true
        });
        empr_Dashboard.loadPartyGrid({
            dataKey: 'PendingSaleOrders',
            url: '/Dashboard/GetPendingSaleOrders',
            cardSelector: '.dash-card-pending-sale-orders',
            tableSelector: '#dashPendingSaleOrders',
            modalTableSelector: '#dashPendingSaleOrdersAll',
            searchSelector: '#dashPendingSaleOrdersSearch',
            viewAllSelector: '.dash-pending-sale-orders-viewall',
            modalId: 'dashPendingSaleOrdersModal',
            skipSort: true,
            skipRowHighlight: true,
            includeBranch: true,
            headings: ['Retail Outlet', 'Total Sale']
        });
        empr_Dashboard.loadPartyGrid({
            dataKey: 'BranchWiseExpenditure',
            url: '/Dashboard/GetBranchWiseExpenditure',
            cardSelector: '.dash-card-branch-expenditure',
            tableSelector: '#dashBranchExpenditure',
            modalTableSelector: '#dashBranchExpenditureAll',
            searchSelector: '#dashBranchExpenditureSearch',
            viewAllSelector: '.dash-branch-expenditure-viewall',
            modalId: 'dashBranchExpenditureModal',
            skipSort: true,
            skipRowHighlight: true,
            includeBranch: true,
            headings: ['Retail Outlet', 'Total Expenditure']
        });
        empr_Dashboard.loadPartyGrid({
            dataKey: 'ContractualAccounting',
            url: '/Dashboard/GetContractualAccounting',
            cardSelector: '.dash-card-contractual-accounting',
            tableSelector: '#dashContractualAccounting',
            modalTableSelector: '#dashContractualAccountingAll',
            searchSelector: '#dashContractualAccountingSearch',
            viewAllSelector: '.dash-contractual-accounting-viewall',
            modalId: 'dashContractualAccountingModal',
            skipSort: true,
            skipRowHighlight: true,
            includeBranch: true,
            includeDuration: true,
            skipProfitBadge: true,
            headings: [
                'Month', 'Qty', 'Shop Price', 'Disc Amt', 'Total Sale',
                'Whole Sale Price', 'Stock Transfer', 'Shop Expenses', 'Factory Transfer',
                'Cash Sale', 'Bank Sale', 'Net Profit (WS Basis)', 'Total Cost', 'Net Profit (Cost Basis)'
            ]
        });
    },

    loadPartyGrid: function (cfg) {
        var dates = empr_Dashboard.getDateRangeParams();
        var qs = dates ? ('fromDate=' + encodeURIComponent(dates.fromDate) + '&toDate=' + encodeURIComponent(dates.toDate)) : '';
        if (cfg.includeBranch) {
            qs = empr_Dashboard.appendBranchParam(qs);
        }
        if (cfg.includeDuration) {
            qs = (qs ? qs + '&' : '') + 'duration=' + encodeURIComponent(empr_Dashboard.getSelectedDuration());
        }
        var $loader = $(cfg.cardSelector + ' .dash-chart-loader');
        $loader.show();

        var xhr = ajaxHelper.ajaxGetJson(cfg.url + '?' + qs, function (data) {
            $loader.hide();
            var columns = [];
            var rows = [];
            var totalRow = null;
            if (data && data.msgType == 1 && data.data) {
                columns = data.data.columns || data.data.Columns || [];
                rows = data.data.rows || data.data.Rows || [];
                totalRow = data.data.totalRow || data.data.TotalRow || null;
            }
            if (!cfg.skipSort) {
                rows = empr_Dashboard.sortPartyGridRows(columns, rows);
            }
            empr_Dashboard.data[cfg.dataKey] = { columns: columns, rows: rows, totalRow: totalRow, cfg: cfg };
            empr_Dashboard.renderDynamicTable(cfg.tableSelector, columns, rows.slice(0, 5), cfg);
            var modalRows = rows;
            if (totalRow) {
                modalRows = rows.slice();
                modalRows.push(totalRow);
            }
            empr_Dashboard.renderDynamicTable(cfg.modalTableSelector, columns, modalRows, cfg);
            $(cfg.searchSelector).val('');
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                empr_Dashboard.data[cfg.dataKey] = { columns: [], rows: [], cfg: cfg };
                empr_Dashboard.renderDynamicTable(cfg.tableSelector, [], [], cfg);
                empr_Dashboard.renderDynamicTable(cfg.modalTableSelector, [], [], cfg);
            });
        }

        $(cfg.viewAllSelector).off('click.emprDashboard').on('click.emprDashboard', function (e) {
            e.preventDefault();
            var el = document.getElementById(cfg.modalId);
            if (el && typeof bootstrap !== 'undefined' && bootstrap.Modal) {
                bootstrap.Modal.getOrCreateInstance(el).show();
            } else if (typeof $ !== 'undefined' && $(el).modal) {
                $(el).modal('show');
            }
        });

        $(cfg.searchSelector).off('input.emprDashboard').on('input.emprDashboard', function () {
            var stored = empr_Dashboard.data[cfg.dataKey] || { columns: [], rows: [], cfg: cfg };
            var q = ($(this).val() || '').toString().toLowerCase();
            var filtered = stored.rows || [];
            if (q) {
                filtered = filtered.filter(function (row) {
                    return (row || []).some(function (cell) {
                        return String(cell != null ? cell : '').toLowerCase().indexOf(q) >= 0;
                    });
                });
            }
            if (stored.totalRow) {
                filtered = filtered.slice();
                filtered.push(stored.totalRow);
            }
            empr_Dashboard.renderDynamicTable(cfg.modalTableSelector, stored.columns || [], filtered, stored.cfg || cfg);
        });
    },

    sortPartyGridRows: function (columns, rows) {
        var statusIdx = empr_Dashboard.findStatusColumnIndex(columns);
        var list = (rows || []).slice();
        list.sort(function (a, b) {
            var rankA = empr_Dashboard.getPartyStatusRank(statusIdx >= 0 ? a[statusIdx] : '');
            var rankB = empr_Dashboard.getPartyStatusRank(statusIdx >= 0 ? b[statusIdx] : '');
            return rankA - rankB;
        });
        return list;
    },

    findStatusColumnIndex: function (columns) {
        for (var i = 0; i < (columns || []).length; i++) {
            if (String(columns[i] || '').toUpperCase().indexOf('STATUS') >= 0) {
                return i;
            }
        }
        return -1;
    },

    getPartyStatusRank: function (status) {
        var key = (status || '').toString().replace(/[\s_]+/g, '').toLowerCase();
        if (key.indexOf('overdue') >= 0) {
            return 0;
        }
        if (key.indexOf('upcoming') >= 0 || key === 'duesoon') {
            return 1;
        }
        return 2;
    },

    getPartyRowClass: function (status) {
        var key = (status || '').toString().replace(/[\s_]+/g, '').toLowerCase();
        if (key.indexOf('overdue') >= 0) {
            return 'dash-row-overdue';
        }
        if (key === 'upcoming' || key === 'duesoon' || key.indexOf('upcoming') >= 0) {
            return 'dash-row-upcoming';
        }
        return '';
    },

    toCamelCaseHeading: function (col) {
        return String(col || '')
            .toLowerCase()
            .split(/[_\s]+/)
            .filter(function (p) { return p; })
            .map(function (p) {
                return p.charAt(0).toUpperCase() + p.slice(1);
            })
            .join(' ');
    },

    renderDynamicTable: function (tableSelector, columns, rows, cfg) {
        var $table = $(tableSelector);
        if (!$table.length) {
            return;
        }
        cfg = cfg || {};
        var $thead = $table.find('thead tr');
        var $tbody = $table.find('tbody');
        $thead.empty();
        $tbody.empty();
        var statusIdx = empr_Dashboard.findStatusColumnIndex(columns);
        var headings = cfg.headings || null;
        var colCount = (columns || []).length;

        if (headings && headings.length) {
            headings.forEach(function (title) {
                $thead.append('<th>' + $('<div/>').text(title).html() + '</th>');
            });
            colCount = Math.max(colCount, headings.length);
        } else {
            (columns || []).forEach(function (col) {
                var title = empr_Dashboard.toCamelCaseHeading(col);
                $thead.append('<th>' + $('<div/>').text(title).html() + '</th>');
            });
        }

        (rows || []).forEach(function (row) {
            var cells = row || [];
            var statusText = statusIdx >= 0 ? cells[statusIdx] : '';
            var rowClass = cfg.skipRowHighlight ? '' : empr_Dashboard.getPartyRowClass(statusText);
            var html = '<tr' + (rowClass ? ' class="' + rowClass + '"' : '') + '>';
            for (var i = 0; i < colCount; i++) {
                var text = cells[i] != null ? String(cells[i]) : '';
                var colName = (columns && columns[i] != null) ? String(columns[i]) : '';
                if (!cfg.skipProfitBadge && colName.toUpperCase().indexOf('PROFIT') >= 0) {
                    html += '<td>' + empr_Dashboard.formatProfitLossCellHtml(text) + '</td>';
                } else {
                    html += '<td>' + empr_Dashboard.formatDynamicCellHtml(text) + '</td>';
                }
            }
            html += '</tr>';
            $tbody.append(html);
        });
    },

    formatProfitLossCellHtml: function (text) {
        var raw = text != null ? String(text) : '';
        var safe = $('<div/>').text(raw).html();
        var isLoss = /\bLoss\b/i.test(raw);
        var badgeClass = isLoss ? 'dash-badge-red' : 'dash-badge-green';
        return '<span class="dash-badge ' + badgeClass + '">' + safe + '</span>';
    },

    isNegativeNumericValue: function (text) {
        var raw = String(text != null ? text : '').trim();
        if (/^(Rs\.\s*)?\(\s*[\d,]+(?:\.\d+)?\s*\)$/i.test(raw)) {
            return true;
        }
        if (/^(Rs\.\s*)?-\s*[\d,]+(?:\.\d+)?$/i.test(raw)) {
            return true;
        }
        return false;
    },

    formatDynamicCellHtml: function (text) {
        var raw = text != null ? String(text) : '';
        var safe = $('<div/>').text(raw).html();
        var key = raw.replace(/[\s_]+/g, '').toLowerCase();
        var badgeClass = '';
        if (key.indexOf('undelivered') >= 0) {
            badgeClass = 'dash-badge-red';
        } else if (key.indexOf('weightslip') >= 0) {
            badgeClass = 'dash-badge-amber';
        } else if (key.indexOf('partiallydelivered') >= 0) {
            badgeClass = 'dash-badge-blue';
        } else if (key === 'overdue' || key.indexOf('overdue') >= 0 || key === 'pending') {
            badgeClass = 'dash-badge-red';
        } else if (key === 'upcoming' || key === 'duesoon' || key === 'partial' || key.indexOf('upcoming') >= 0) {
            badgeClass = 'dash-badge-amber';
        } else if (key === 'clear' || key === 'current') {
            badgeClass = 'dash-badge-green';
        }
        if (badgeClass) {
            return '<span class="dash-badge ' + badgeClass + '">' + safe + '</span>';
        }
        if (empr_Dashboard.isNegativeNumericValue(raw)) {
            return '<span class="dash-cell-negative">' + safe + '</span>';
        }
        return safe;
    },

    getSelectedDuration: function () {
        var duration = 'Month';
        var instance = $('#dashDuration').dxSelectBox('instance');
        if (instance) {
            duration = instance.option('value') || 'Month';
        } else if (empr_Dashboard.data && empr_Dashboard.data.SelectedDuration) {
            duration = empr_Dashboard.data.SelectedDuration;
        }
        return duration;
    },

    loadDailyReceived: function () {
        var dates = empr_Dashboard.getDateRangeParams();
        var duration = empr_Dashboard.getSelectedDuration();
        var qs = dates
            ? ('fromDate=' + encodeURIComponent(dates.fromDate) + '&toDate=' + encodeURIComponent(dates.toDate) + '&duration=' + encodeURIComponent(duration))
            : ('duration=' + encodeURIComponent(duration));
        qs = empr_Dashboard.appendBranchParam(qs);
        var $loader = $('.dash-card-daily-received .dash-chart-loader');
        $loader.show();

        var xhr = ajaxHelper.ajaxGetJson('/Dashboard/GetDailyReceived?' + qs, function (data) {
            $loader.hide();
            var points = [];
            if (data && data.msgType == 1 && data.data) {
                var rawPoints = data.data.points || data.data.Points || [];
                points = rawPoints.map(function (p) {
                    return {
                        Label: p.Label != null ? p.Label : p.label,
                        Value: p.Value != null ? p.Value : p.value
                    };
                });
            }
            empr_Dashboard.data.DailyReceived = points;
            empr_Dashboard.InitDailyReceived();
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                empr_Dashboard.data.DailyReceived = [];
                empr_Dashboard.InitDailyReceived();
            });
        }
    },

    loadTotalSales: function () {
        var dates = empr_Dashboard.getDateRangeParams();
        var duration = empr_Dashboard.getSelectedDuration();
        var qs = dates
            ? ('fromDate=' + encodeURIComponent(dates.fromDate) + '&toDate=' + encodeURIComponent(dates.toDate) + '&duration=' + encodeURIComponent(duration))
            : ('duration=' + encodeURIComponent(duration));
        qs = empr_Dashboard.appendBranchParam(qs);
        var $loader = $('.dash-card-total-sales .dash-chart-loader');
        $loader.show();

        var xhr = ajaxHelper.ajaxGetJson('/Dashboard/GetTotalSales?' + qs, function (data) {
            $loader.hide();
            var points = [];
            if (data && data.msgType == 1 && data.data) {
                var rawPoints = data.data.points || data.data.Points || [];
                points = rawPoints.map(function (p) {
                    return {
                        Label: p.Label != null ? p.Label : p.label,
                        Value: p.Value != null ? p.Value : p.value,
                        Trend: p.Trend != null ? p.Trend : p.trend
                    };
                });
            }
            empr_Dashboard.data.DailySales = points;
            empr_Dashboard.InitDailySales();
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                empr_Dashboard.data.DailySales = [];
                empr_Dashboard.InitDailySales();
            });
        }
    },

    loadSalesByCategory: function () {
        var dates = empr_Dashboard.getDateRangeParams();
        var qs = dates ? ('fromDate=' + encodeURIComponent(dates.fromDate) + '&toDate=' + encodeURIComponent(dates.toDate)) : '';
        qs = empr_Dashboard.appendBranchParam(qs);
        var $loader = $('.dash-card-sales-category .dash-chart-loader');
        $loader.show();

        var xhr = ajaxHelper.ajaxGetJson('/Dashboard/GetSalesByCategory?' + qs, function (data) {
            $loader.hide();
            var items = [];
            var total = 0;
            if (data && data.msgType == 1 && data.data) {
                var rawItems = data.data.items || data.data.Items || [];
                items = rawItems.map(function (p) {
                    return {
                        Label: p.Label != null ? p.Label : p.label,
                        Value: p.Value != null ? p.Value : p.value,
                        Trend: p.Trend != null ? p.Trend : p.trend,
                        Color: p.Color != null ? p.Color : p.color
                    };
                });
                total = parseFloat(data.data.total != null ? data.data.total : data.data.Total) || 0;
            }
            empr_Dashboard.data.SalesByCategory = items;
            $('#dashTotalSalesAmount').text('Rs. ' + Math.round(total).toLocaleString('en-US'));
            empr_Dashboard.renderSalesCategoryLegend(items);
            empr_Dashboard.InitSalesByCategory();
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                empr_Dashboard.data.SalesByCategory = [];
                $('#dashTotalSalesAmount').text('Rs. 0');
                empr_Dashboard.renderSalesCategoryLegend([]);
                empr_Dashboard.InitSalesByCategory();
            });
        }
    },

    renderSalesCategoryLegend: function (items) {
        var $legend = $('#dashSalesCategoryLegend');
        if (!$legend.length) {
            return;
        }
        $legend.empty();
        (items || []).forEach(function (item) {
            var pct = Math.round(parseFloat(item.Value) || 0);
            var color = item.Color || '#055a87';
            var label = item.Label || '';
            $legend.append(
                '<li><i style="background:' + color + '"></i><span>' + $('<div/>').text(label).html() + '</span><b>' + pct + '%</b></li>'
            );
        });
    },

    getDateRangeParams: function () {
        var text = ($('.dash-date span').text() || '').trim();
        var parts = text.split(' - ');
        if (parts.length !== 2) {
            return null;
        }
        var fromDate = empr_Dashboard.parseDashDateToIso(parts[0].trim());
        var toDate = empr_Dashboard.parseDashDateToIso(parts[1].trim());
        if (!fromDate || !toDate) {
            return null;
        }
        return { fromDate: fromDate, toDate: toDate };
    },

    getBranchParam: function () {
        var $branch = $('#dashBranch');
        if ($branch.length && $branch.data('dxSelectBox')) {
            var instance = $branch.dxSelectBox('instance');
            if (instance) {
                var val = instance.option('value');
                if (val != null && val !== '') {
                    return String(val);
                }
                return '';
            }
        }
        if (empr_Dashboard.selectedBranch != null && empr_Dashboard.selectedBranch !== '') {
            return String(empr_Dashboard.selectedBranch);
        }
        return '';
    },

    appendBranchParam: function (qs) {
        var bcode = empr_Dashboard.getBranchParam();
        return (qs ? qs + '&' : '') + 'bcode=' + encodeURIComponent(bcode);
    },

    parseDashDateToIso: function (text) {
        var months = { Jan: 0, Feb: 1, Mar: 2, Apr: 3, May: 4, Jun: 5, Jul: 6, Aug: 7, Sep: 8, Oct: 9, Nov: 10, Dec: 11 };
        var bits = text.split(/\s+/);
        if (bits.length !== 3) {
            return null;
        }
        var day = parseInt(bits[0], 10);
        var month = months[bits[1]];
        var year = parseInt(bits[2], 10);
        if (isNaN(day) || month === undefined || isNaN(year)) {
            return null;
        }
        var d = new Date(year, month, day);
        var mm = ('0' + (d.getMonth() + 1)).slice(-2);
        var dd = ('0' + d.getDate()).slice(-2);
        return d.getFullYear() + '-' + mm + '-' + dd;
    },

    loadKpis: function () {
        var dates = empr_Dashboard.getDateRangeParams();
        var qs = dates ? ('fromDate=' + encodeURIComponent(dates.fromDate) + '&toDate=' + encodeURIComponent(dates.toDate)) : '';
        var bcode = empr_Dashboard.getBranchParam();
        var kpiQs = qs + (qs ? '&' : '') + 'bcode=' + encodeURIComponent(bcode);

        empr_Dashboard.loadDynamicKpi('bank', '/Dashboard/GetBankPosition?' + kpiQs);
        empr_Dashboard.loadDynamicKpi('cash', '/Dashboard/GetCashPosition?' + kpiQs);
        empr_Dashboard.loadDynamicKpi('receivables', '/Dashboard/GetReceivables?' + kpiQs);
        empr_Dashboard.loadDynamicKpi('payables', '/Dashboard/GetPayables?' + kpiQs);
        empr_Dashboard.loadDynamicKpi('inventory', '/Dashboard/GetInventory?' + kpiQs);
        empr_Dashboard.loadDynamicKpi('creditInvoice', '/Dashboard/GetSaleOrders?' + kpiQs);
    },

    loadDynamicKpi: function (key, url) {
        var $card = $('.dash-kpi[data-kpi="' + key + '"]');
        if (!$card.length) {
            return;
        }
        var $value = $card.find('.dash-kpi-value');
        var $loader = $card.find('.dash-kpi-loader');
        var format = $card.data('format') || 'rs';
        $loader.show();
        $value.text(empr_Dashboard.formatKpiValue(0, format)).attr('data-raw', '0').removeClass('dash-kpi-negative');

        var xhr = ajaxHelper.ajaxGetJson(url, function (data) {
            $loader.hide();
            var amount = 0;
            if (data && data.msgType == 1 && data.data) {
                var raw = data.data.value != null ? data.data.value : data.data.Value;
                amount = parseFloat(raw);
                if (isNaN(amount)) {
                    amount = 0;
                }
            }
            $value.attr('data-raw', amount);
            empr_Dashboard.animateCounter($value, amount, format);
        }, false, true);
        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                $value.attr('data-raw', '0');
                empr_Dashboard.animateCounter($value, 0, format);
            });
        }
    },

    animateCounter: function ($el, target, format) {
        if (!$el || !$el.length) {
            return;
        }
        target = Number(target);
        if (isNaN(target)) {
            target = 0;
        }
        var duration = 900;
        var start = 0;
        var startTime = null;

        function applyValue(val) {
            $el.text(empr_Dashboard.formatKpiValue(val, format));
            if (val < 0) {
                $el.addClass('dash-kpi-negative');
            } else {
                $el.removeClass('dash-kpi-negative');
            }
        }

        function step(timestamp) {
            if (!startTime) {
                startTime = timestamp;
            }
            var progress = Math.min((timestamp - startTime) / duration, 1);
            var eased = 1 - Math.pow(1 - progress, 3);
            var current = start + (target - start) * eased;
            applyValue(current);
            if (progress < 1) {
                window.requestAnimationFrame(step);
            } else {
                applyValue(target);
            }
        }

        window.requestAnimationFrame(step);
    },

    formatKpiValue: function (value, format) {
        var n = Math.round(Number(value) || 0);
        var negative = n < 0;
        var abs = Math.abs(n).toLocaleString('en-US');
        var num = negative ? '(' + abs + ')' : abs;
        if (format === 'kg') {
            return num + ' Pcs';
        }
        if (format === 'int') {
            return num;
        }
        return 'Rs. ' + num;
    },

    InitDurationDDL: function () {
        var durations = empr_Dashboard.data.Durations || [];
        var selected = empr_Dashboard.data.SelectedDuration || 'Month';
        $('#dashDuration').dxSelectBox({
            dataSource: durations,
            valueExpr: 'Key',
            displayExpr: 'Text',
            value: selected,
            width: '100%',
            height: 40,
            dropDownOptions: {
                height: 'auto',
            },
            onValueChanged: function (e) {
                if (e.value) {
                    empr_Dashboard.updateDateRangeLabel(e.value);
                }
            },
        });
    },

    InitBranchDDL: function () {
        var selectedValue = empr_Dashboard.selectedBranch != null && empr_Dashboard.selectedBranch !== ''
            ? empr_Dashboard.selectedBranch
            : null;
        // Use Dashboard/GetBranch (same DropdownService.GetBranchForStockReport as PartyReports).
        // SalesInvoiceReport/GetBranch cannot be called from Home: ExtractMenuCode redirects when Referer has no Code=.
        ajaxHelper.ajaxGetJson("/Dashboard/GetBranch", function (data) {
            if (data.msgType == 1) {
                $('#dashBranch').dxSelectBox({
                    dataSource: data.data,
                    displayExpr: 'value',
                    valueExpr: 'key',
                    value: selectedValue,
                    searchEnabled: true,
                    width: '100%',
                    placeholder: 'Select Branch',
                    showClearButton: true,
                    dropDownOptions: {
                        height: 'auto',
                    },
                    pagingEnabled: true,
                    searchTimeout: 500,
                    onValueChanged: function (e) {
                        empr_Dashboard.selectedBranch = (e.value != null && e.value !== '') ? e.value : null;
                    },
                });
            }
        }, false, true);
    },

    updateDateRangeLabel: function (duration) {
        var now = new Date();
        now.setHours(0, 0, 0, 0);
        var start = new Date(now);

        if (duration === 'Today') {
            start = new Date(now);
        } else if (duration === 'Week') {
            start.setDate(start.getDate() - 6);
        } else if (duration === 'Month') {
            start.setMonth(start.getMonth() - 1);
            start.setDate(start.getDate() + 1);
        } else if (duration === 'Last3Months') {
            start.setMonth(start.getMonth() - 3);
            start.setDate(start.getDate() + 1);
        } else if (duration === 'Last6Months') {
            start.setMonth(start.getMonth() - 6);
            start.setDate(start.getDate() + 1);
        } else {
            start.setMonth(start.getMonth() - 1);
            start.setDate(start.getDate() + 1);
        }

        $('.dash-date span').text(empr_Dashboard.formatDashDate(start) + ' - ' + empr_Dashboard.formatDashDate(now));
    },

    formatDashDate: function (date) {
        var months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
        var day = ('0' + date.getDate()).slice(-2);
        return day + ' ' + months[date.getMonth()] + ' ' + date.getFullYear();
    },

    bindRefresh: function () {
        $('.dash-refresh').off('click.emprDashboard').on('click.emprDashboard', function (e) {
            e.preventDefault();
            empr_Dashboard.refresh();
        });
    },

    refresh: function () {
        var duration = 'Month';
        var instance = $('#dashDuration').dxSelectBox('instance');
        if (instance) {
            duration = instance.option('value') || 'Month';
        }
        var $branch = $('#dashBranch');
        if ($branch.length && $branch.data('dxSelectBox')) {
            var branchInstance = $branch.dxSelectBox('instance');
            if (branchInstance) {
                var branchVal = branchInstance.option('value');
                empr_Dashboard.selectedBranch = (branchVal != null && branchVal !== '') ? branchVal : null;
            }
        }
        $("#Loader").css('display', 'flex').show();
        $('#dashboardContent').load('/Dashboard/Index?duration=' + encodeURIComponent(duration), function (response, status) {
            if (status === 'success') {
                empr_Dashboard.init();
            }
            $("#Loader").hide();
        });
    },

    InitDailySales: function () {
        var $chart = $('#dashDailySales');
        if (!$chart.length) {
            return;
        }
        if ($chart.data('dxChart')) {
            $chart.dxChart('dispose');
        }
        $chart.dxChart({
            dataSource: empr_Dashboard.data.DailySales || [],
            palette: ['#055a87', '#7f76ff'],
            commonSeriesSettings: {
                argumentField: 'Label',
            },
            series: [
                { type: 'bar', valueField: 'Value', name: 'Sales (Rs.)' },
                { type: 'spline', valueField: 'Trend', name: 'Trend', point: { visible: true, size: 6 } },
            ],
            valueAxis: {
                label: { format: { type: 'fixedPoint', precision: 0 } },
            },
            legend: {
                verticalAlignment: 'top',
                horizontalAlignment: 'center',
            },
            tooltip: {
                enabled: true,
                format: { type: 'fixedPoint', precision: 0 },
            },
            export: { enabled: false },
        });
    },

    InitSalesByCategory: function () {
        var $chart = $('#dashSalesCategory');
        if (!$chart.length) {
            return;
        }
        if ($chart.data('dxPieChart')) {
            $chart.dxPieChart('dispose');
        }
        // Value = PERCENTAGE for labels; pie slices sized by NET_AMT (Trend) so all items render correctly
        var src = (empr_Dashboard.data.SalesByCategory || []).map(function (p) {
            return {
                Label: p.Label,
                Value: (p.Trend != null && !isNaN(p.Trend)) ? Number(p.Trend) : Number(p.Value) || 0,
                Percentage: p.Value,
                Color: p.Color
            };
        });
        $chart.dxPieChart({
            type: 'doughnut',
            dataSource: src,
            innerRadius: 0.65,
            legend: { visible: false },
            series: [{
                argumentField: 'Label',
                valueField: 'Value',
                label: { visible: false },
            }],
            customizePoint: function (point) {
                return { color: point.data.Color };
            },
            tooltip: {
                enabled: true,
                customizeTooltip: function (arg) {
                    var pct = arg.point && arg.point.data ? arg.point.data.Percentage : arg.value;
                    return { text: arg.argumentText + ': ' + Math.round(pct) + '%' };
                },
            },
            export: { enabled: false },
        });
    },

    InitDailyReceived: function () {
        var $chart = $('#dashDailyReceived');
        if (!$chart.length) {
            return;
        }
        if ($chart.data('dxChart')) {
            $chart.dxChart('dispose');
        }
        $chart.dxChart({
            dataSource: empr_Dashboard.data.DailyReceived || [],
            commonSeriesSettings: {
                argumentField: 'Label',
                type: 'area',
            },
            series: [
                {
                    valueField: 'Value',
                    name: 'Received',
                    color: '#055a87',
                    opacity: 0.25,
                    border: { visible: true, width: 2, color: '#055a87' },
                    point: { visible: true, size: 7 },
                },
            ],
            argumentAxis: {
                valueMarginsEnabled: false,
            },
            valueAxis: {
                label: { format: { type: 'fixedPoint', precision: 0 } },
            },
            legend: { visible: false },
            tooltip: {
                enabled: true,
                format: { type: 'fixedPoint', precision: 0 },
            },
            export: { enabled: false },
        });
    },

    loadContractsResult: function () {
        var dates = empr_Dashboard.getDateRangeParams();
        var qs = dates ? ('fromDate=' + encodeURIComponent(dates.fromDate) + '&toDate=' + encodeURIComponent(dates.toDate)) : '';
        var $loader = $('.dash-card-contracts-result .dash-chart-loader');
        $loader.show();

        var xhr = ajaxHelper.ajaxGetJson('/Dashboard/GetContractsResult?' + qs, function (data) {
            $loader.hide();
            var profitContracts = 0;
            var lossContracts = 0;
            var totalContracts = 0;
            var totalProfit = 0;
            var totalLoss = 0;
            if (data && data.msgType == 1 && data.data) {
                profitContracts = Math.round(parseFloat(data.data.profitContracts != null ? data.data.profitContracts : data.data.ProfitContracts) || 0);
                lossContracts = Math.round(parseFloat(data.data.lossContracts != null ? data.data.lossContracts : data.data.LossContracts) || 0);
                totalContracts = Math.round(parseFloat(data.data.totalContracts != null ? data.data.totalContracts : data.data.TotalContracts) || 0);
                totalProfit = Math.round(parseFloat(data.data.totalProfit != null ? data.data.totalProfit : data.data.TotalProfit) || 0);
                totalLoss = Math.round(parseFloat(data.data.totalLoss != null ? data.data.totalLoss : data.data.TotalLoss) || 0);
            }
            empr_Dashboard.applyContractsResult({
                profitContracts: profitContracts,
                lossContracts: lossContracts,
                totalContracts: totalContracts,
                totalProfit: totalProfit,
                totalLoss: totalLoss
            });
        }, false, true);

        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                empr_Dashboard.applyContractsResult({
                    profitContracts: 0,
                    lossContracts: 0,
                    totalContracts: 0,
                    totalProfit: 0,
                    totalLoss: 0
                });
            });
        }
    },

    applyContractsResult: function (result) {
        result = result || {};
        var profitContracts = Math.round(parseFloat(result.profitContracts) || 0);
        var lossContracts = Math.round(parseFloat(result.lossContracts) || 0);
        var totalContracts = Math.round(parseFloat(result.totalContracts) || 0);
        var totalProfit = Math.round(parseFloat(result.totalProfit) || 0);
        var totalLoss = Math.round(parseFloat(result.totalLoss) || 0);

        empr_Dashboard.data.ContractsResult = [
            { Label: 'Profit Contracts', Value: profitContracts, Color: '#055a87' },
            { Label: 'Loss Contracts', Value: lossContracts, Color: '#c0392b' }
        ];
        empr_Dashboard.data.TotalProfit = 'Rs. ' + totalProfit.toLocaleString('en-US');
        empr_Dashboard.data.TotalLoss = 'Rs. ' + totalLoss.toLocaleString('en-US');

        $('#dashContractsResultTotal').text(totalContracts.toLocaleString('en-US'));
        $('#dashProfitContractsCount').text(profitContracts.toLocaleString('en-US'));
        $('#dashLossContractsCount').text(lossContracts.toLocaleString('en-US'));
        $('#dashTotalContractsCount').text(totalContracts.toLocaleString('en-US'));
        $('#dashTotalProfit').text(empr_Dashboard.data.TotalProfit);
        $('#dashTotalLoss').text(empr_Dashboard.data.TotalLoss);
        empr_Dashboard.InitContractsResult();
    },

    InitContractsResult: function () {
        var $chart = $('#dashContractsResult');
        if (!$chart.length) {
            return;
        }
        if ($chart.data('dxPieChart')) {
            $chart.dxPieChart('dispose');
        }
        empr_Dashboard.CreateDoughnut('#dashContractsResult', empr_Dashboard.data.ContractsResult || [], '');
    },

    CreateDoughnut: function (div, dataSrc, suffix) {
        $(div).dxPieChart({
            type: 'doughnut',
            dataSource: dataSrc,
            innerRadius: 0.65,
            legend: { visible: false },
            series: [{
                argumentField: 'Label',
                valueField: 'Value',
                label: { visible: false },
            }],
            customizePoint: function (point) {
                return { color: point.data.Color };
            },
            tooltip: {
                enabled: true,
                customizeTooltip: function (arg) {
                    return { text: arg.argumentText + ': ' + arg.valueText + suffix };
                },
            },
            export: { enabled: false },
        });
    },
};
