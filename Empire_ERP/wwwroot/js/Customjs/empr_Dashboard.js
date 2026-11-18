var empr_Dashboard = {
    data: null,
    selectedBranch: null,
    sizeStockItems: [],
    categoryStockItems: [],
    barColor: '#2F80ED',
    chartColors: ['#2F80ED', '#1f8a8a', '#7f76ff', '#e67e22', '#e6b422', '#04003b', '#6fa8c7', '#c0392b', '#9aa5ad', '#1f2d3d'],

    init: function () {
        var raw = $('#emprDashboard').data('chart');
        if (!raw) {
            return;
        }
        empr_Dashboard.data = raw;
        empr_Dashboard.InitDurationDDL();
        empr_Dashboard.InitBranchDDL();
        empr_Dashboard.bindRefresh();
        empr_Dashboard.bindStockViewDetails();
        empr_Dashboard.loadKpis();
        empr_Dashboard.loadPhase2Widgets();
        empr_Dashboard.loadFinalWidgets();
    },

    getFilterQueryString: function () {
        var dates = empr_Dashboard.getDateRangeParams();
        var qs = dates ? ('fromDate=' + encodeURIComponent(dates.fromDate) + '&toDate=' + encodeURIComponent(dates.toDate)) : '';
        var bcode = empr_Dashboard.getBranchParam();
        return qs + (qs ? '&' : '') + 'bcode=' + encodeURIComponent(bcode);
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
        var kpiQs = empr_Dashboard.getFilterQueryString();
        empr_Dashboard.loadDynamicKpi('totalSales', '/Dashboard/GetTotalSalesKpi?' + kpiQs);
        empr_Dashboard.loadDynamicKpi('cashSales', '/Dashboard/GetCashSales?' + kpiQs);
        empr_Dashboard.loadDynamicKpi('cardSales', '/Dashboard/GetCardSales?' + kpiQs);
        empr_Dashboard.loadDynamicKpi('totalBills', '/Dashboard/GetTotalBills?' + kpiQs);
    },

    loadDynamicKpi: function (key, url) {
        var $card = $('.dash-kpi[data-kpi="' + key + '"]');
        if (!$card.length) {
            return;
        }
        var $value = $card.find('.dash-kpi-value');
        var $pct = $card.find('.dash-kpi-pct');
        var $loader = $card.find('.dash-kpi-loader');
        var format = $card.data('format') || 'rs';
        var pctMode = $card.data('pct-mode') || 'trend';
        var pctLabel = $card.data('pct-label') || '';
        $loader.show();
        $value.text(empr_Dashboard.formatKpiValue(0, format)).attr('data-raw', '0').removeClass('dash-kpi-negative');
        if ($pct.length) {
            $pct.removeClass('dash-pct-up dash-pct-down').text(pctLabel);
        }

        var xhr = ajaxHelper.ajaxGetJson(url, function (data) {
            $loader.hide();
            var amount = 0;
            var percentage = 0;
            if (data && data.msgType == 1 && data.data) {
                var raw = data.data.value != null ? data.data.value : data.data.Value;
                amount = parseFloat(raw);
                if (isNaN(amount)) {
                    amount = 0;
                }
                var pctRaw = data.data.percentage != null ? data.data.percentage : data.data.Percentage;
                percentage = parseFloat(pctRaw);
                if (isNaN(percentage)) {
                    percentage = 0;
                }
            }
            $value.attr('data-raw', amount);
            empr_Dashboard.animateCounter($value, amount, format);
            empr_Dashboard.bindKpiPercentage($pct, percentage, pctMode, pctLabel);
        }, false, true);
        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                $value.attr('data-raw', '0');
                empr_Dashboard.animateCounter($value, 0, format);
                empr_Dashboard.bindKpiPercentage($pct, 0, pctMode, pctLabel);
            });
        }
    },

    bindKpiPercentage: function ($pct, percentage, pctMode, pctLabel) {
        if (!$pct || !$pct.length) {
            return;
        }
        percentage = Number(percentage);
        if (isNaN(percentage)) {
            percentage = 0;
        }
        var absPct = Math.abs(percentage);
        var pctText = (Math.round(absPct * 10) / 10).toLocaleString('en-US', {
            minimumFractionDigits: 0,
            maximumFractionDigits: 1
        });
        $pct.removeClass('dash-pct-up dash-pct-down');
        if (pctMode === 'share') {
            $pct.text(pctText + '% ' + (pctLabel || 'of total sales'));
            return;
        }
        if (percentage < 0) {
            $pct.addClass('dash-pct-down').text('↓ ' + pctText + '% ' + (pctLabel || 'vs previous period'));
        } else {
            $pct.addClass('dash-pct-up').text('↑ ' + pctText + '% ' + (pctLabel || 'vs previous period'));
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
        if (format === 'int') {
            return num;
        }
        return 'Rs. ' + num;
    },

    formatNumber: function (value, decimals) {
        var n = Number(value);
        if (isNaN(n)) {
            n = 0;
        }
        var d = decimals == null ? 0 : decimals;
        return n.toLocaleString('en-US', {
            minimumFractionDigits: d,
            maximumFractionDigits: d
        });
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
        ajaxHelper.ajaxGetJson("/Dashboard/GetBranch", function (data) {
            if (data.msgType == 1) {
                $('#dashBranch').dxSelectBox({
                    dataSource: data.data,
                    displayExpr: 'value',
                    valueExpr: 'key',
                    value: selectedValue,
                    searchEnabled: true,
                    width: '100%',
                    placeholder: 'All Shops',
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
        } else if (duration === 'ThisMonth') {
            start = new Date(now.getFullYear(), now.getMonth(), 1);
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

    loadPhase2Widgets: function () {
        var qs = empr_Dashboard.getFilterQueryString();
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-shop-sales',
            url: '/Dashboard/GetShopWiseSales?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderBarChart('#dashShopWiseSales', items, {
                    color: empr_Dashboard.barColor,
                    showLabels: true,
                    labelFormat: 'compact'
                });
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-sales-trend',
            url: '/Dashboard/GetSalesTrend?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderLineChart('#dashSalesTrend', items);
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-category-sales',
            url: '/Dashboard/GetCategoryWiseSales?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderDonut('#dashCategorySales', items, '#dashCategorySalesLegend');
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-top-shops',
            url: '/Dashboard/GetTopPerformingShops?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderShopRankTable('#dashTopShops', items);
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-lowest-shops',
            url: '/Dashboard/GetLowestPerformingShops?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderShopRankTable('#dashLowestShops', items);
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-payment-method',
            url: '/Dashboard/GetPaymentMethodAnalysis?' + qs,
            onSuccess: function (items) {
                var colored = (items || []).map(function (item, idx) {
                    return {
                        label: item.label || item.Label,
                        value: item.value != null ? item.value : item.Value,
                        color: idx === 0 ? empr_Dashboard.barColor : '#e6b422'
                    };
                });
                empr_Dashboard.renderDonut('#dashPaymentMethod', colored, '#dashPaymentMethodLegend');
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-shop-customers',
            url: '/Dashboard/GetShopWiseCustomerCount?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderBarChart('#dashShopCustomers', items, {
                    color: empr_Dashboard.barColor,
                    showLabels: true,
                    labelFormat: 'int'
                });
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-shop-returns',
            url: '/Dashboard/GetShopWiseReturnCount?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderBarChart('#dashShopReturns', items, {
                    color: '#c0392b',
                    showLabels: true,
                    labelFormat: 'int'
                });
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-avg-bill',
            url: '/Dashboard/GetAverageBillValue?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderBarChart('#dashAvgBill', items, {
                    color: empr_Dashboard.barColor,
                    showLabels: true,
                    labelFormat: 'compact'
                });
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-size-stock',
            url: '/Dashboard/GetSizeWiseStock?' + qs,
            onSuccess: function (items) {
                var sorted = empr_Dashboard.sortItemsDesc(items);
                empr_Dashboard.sizeStockItems = sorted;
                empr_Dashboard.renderBarChart('#dashSizeStock', sorted.slice(0, 5), {
                    color: empr_Dashboard.barColor,
                    showLabels: true,
                    labelFormat: 'int'
                });
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-color-stock',
            url: '/Dashboard/GetColorWiseStock?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderDonut('#dashColorStock', items, '#dashColorStockLegend');
            }
        });
    },

    loadFinalWidgets: function () {
        var qs = empr_Dashboard.getFilterQueryString();
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-category-stock',
            url: '/Dashboard/GetCategoryWiseStock?' + qs,
            onSuccess: function (items) {
                var sorted = empr_Dashboard.sortItemsDesc(items);
                empr_Dashboard.categoryStockItems = sorted;
                empr_Dashboard.renderHorizontalBarChart('#dashCategoryStock', sorted.slice(0, 5));
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-low-stock',
            url: '/Dashboard/GetLowStockAlerts?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderLowStockTable('#dashLowStock', items);
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-top-items',
            url: '/Dashboard/GetTopSellingItems?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderTopSellingList('#dashTopSellingItems', items);
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-stock-by-shop',
            url: '/Dashboard/GetStockByShop?' + qs,
            onSuccess: function (items) {
                empr_Dashboard.renderStockByShopList('#dashStockByShop', items);
            }
        });
        empr_Dashboard.loadChartWidget({
            cardSelector: '.dash-card-total-stock',
            url: '/Dashboard/GetTotalStock?' + qs,
            onSuccess: function (items, payload) {
                empr_Dashboard.renderTotalStock(payload);
            }
        });
    },

    loadChartWidget: function (cfg) {
        var $card = $(cfg.cardSelector);
        if (!$card.length) {
            return;
        }
        var $loader = $card.find('.dash-chart-loader');
        $loader.show();
        var xhr = ajaxHelper.ajaxGetJson(cfg.url, function (data) {
            $loader.hide();
            var items = [];
            var payload = {};
            if (data && data.msgType == 1 && data.data) {
                payload = data.data;
                items = data.data.items || data.data.Items || [];
            }
            if (typeof cfg.onSuccess === 'function') {
                cfg.onSuccess(items, payload);
            }
        }, false, true);
        if (xhr && xhr.fail) {
            xhr.fail(function () {
                $loader.hide();
                if (typeof cfg.onSuccess === 'function') {
                    cfg.onSuccess([], {});
                }
            });
        }
    },

    normalizeItems: function (items) {
        return (items || []).map(function (item) {
            return {
                label: item.label != null ? item.label : (item.Label != null ? item.Label : ''),
                value: parseFloat(item.value != null ? item.value : item.Value) || 0,
                color: item.color || item.Color || null,
                percentage: item.percentage != null ? item.percentage : item.Percentage,
                sno: item.sno != null ? item.sno : item.Sno,
                name: item.name != null ? item.name : item.Name
            };
        });
    },

    sortItemsDesc: function (items) {
        return empr_Dashboard.normalizeItems(items).slice().sort(function (a, b) {
            return b.value - a.value;
        });
    },

    bindStockViewDetails: function () {
        $('#dashSizeStockViewDetails').off('click.emprDashboard').on('click.emprDashboard', function (e) {
            e.preventDefault();
            var $modal = $('#dashSizeStockModal');
            if (!$modal.length) {
                return;
            }
            $modal.off('shown.bs.modal.emprDashboard').on('shown.bs.modal.emprDashboard', function () {
                empr_Dashboard.renderBarChart('#dashSizeStockAll', empr_Dashboard.sizeStockItems, {
                    color: empr_Dashboard.barColor,
                    showLabels: true,
                    labelFormat: 'int'
                });
            });
            $modal.modal('show');
        });

        $('#dashCategoryStockViewDetails').off('click.emprDashboard').on('click.emprDashboard', function (e) {
            e.preventDefault();
            var $modal = $('#dashCategoryStockModal');
            if (!$modal.length) {
                return;
            }
            $modal.off('shown.bs.modal.emprDashboard').on('shown.bs.modal.emprDashboard', function () {
                empr_Dashboard.renderHorizontalBarChart('#dashCategoryStockAll', empr_Dashboard.categoryStockItems, {
                    fullHeight: true
                });
            });
            $modal.modal('show');
        });
    },

    formatCompactValue: function (value) {
        var n = Number(value);
        if (isNaN(n)) {
            n = 0;
        }
        var abs = Math.abs(n);
        if (abs >= 1000000) {
            var millions = n / 1000000;
            return (Math.round(millions * 10) / 10).toLocaleString('en-US', {
                minimumFractionDigits: 0,
                maximumFractionDigits: 1
            }) + 'M';
        }
        if (abs >= 1000) {
            var thousands = n / 1000;
            return (Math.round(thousands * 10) / 10).toLocaleString('en-US', {
                minimumFractionDigits: 0,
                maximumFractionDigits: 1
            }) + 'K';
        }
        return empr_Dashboard.formatNumber(n, 0);
    },

    buildBarLabelOptions: function (options) {
        options = options || {};
        return {
            visible: !!options.showLabels,
            position: 'outside',
            backgroundColor: 'transparent',
            border: {
                visible: false
            },
            font: {
                color: '#1f2d3d',
                size: 12,
                weight: 700,
                family: 'Poppins, sans-serif'
            },
            customizeText: function () {
                if (options.labelFormat === 'compact') {
                    return empr_Dashboard.formatCompactValue(this.value);
                }
                return empr_Dashboard.formatNumber(this.value, 0);
            }
        };
    },

    getValueAxisOptions: function (data) {
        var maxValue = 0;
        (data || []).forEach(function (item) {
            var val = Math.abs(Number(item.value) || 0);
            if (val > maxValue) {
                maxValue = val;
            }
        });
        var axisMax = maxValue <= 0 ? 1 : maxValue * 1.2;
        return {
            endOnTick: false,
            visualRange: {
                startValue: 0,
                endValue: axisMax
            },
            maxValueMargin: 0.18,
            label: {
                format: { type: 'fixedPoint', precision: 0 },
                customizeText: function () {
                    return empr_Dashboard.formatCompactValue(this.value);
                }
            },
            grid: { color: '#e8eef3' }
        };
    },

    renderBarChart: function (selector, items, options) {
        var $chart = $(selector);
        if (!$chart.length || typeof $chart.dxChart !== 'function') {
            return;
        }
        options = options || {};
        var data = empr_Dashboard.normalizeItems(items);
        if ($chart.data('dxChart')) {
            $chart.dxChart('dispose');
        }
        $chart.dxChart({
            dataSource: data,
            palette: [options.color || empr_Dashboard.barColor],
            commonSeriesSettings: {
                argumentField: 'label',
                type: 'bar',
                valueField: 'value',
                cornerRadius: 4,
                label: empr_Dashboard.buildBarLabelOptions(options)
            },
            series: [{ name: 'Value' }],
            legend: { visible: false },
            argumentAxis: {
                label: {
                    overlappingBehavior: 'rotate',
                    rotationAngle: data.length > 8 ? 45 : 0
                }
            },
            valueAxis: empr_Dashboard.getValueAxisOptions(data),
            tooltip: {
                enabled: true,
                customizeTooltip: function (arg) {
                    return { text: arg.argumentText + ': ' + empr_Dashboard.formatNumber(arg.value, 0) };
                }
            },
            export: { enabled: false }
        });
    },

    renderLineChart: function (selector, items) {
        var $chart = $(selector);
        if (!$chart.length || typeof $chart.dxChart !== 'function') {
            return;
        }
        var data = empr_Dashboard.normalizeItems(items);
        if ($chart.data('dxChart')) {
            $chart.dxChart('dispose');
        }
        $chart.dxChart({
            dataSource: data,
            palette: [empr_Dashboard.barColor],
            commonSeriesSettings: {
                argumentField: 'label',
                type: 'spline',
                valueField: 'value',
                point: { visible: true, size: 7 }
            },
            series: [{ name: 'Sales' }],
            legend: {
                verticalAlignment: 'top',
                horizontalAlignment: 'center'
            },
            valueAxis: {
                label: { format: { type: 'fixedPoint', precision: 0 } }
            },
            tooltip: {
                enabled: true,
                customizeTooltip: function (arg) {
                    return { text: arg.argumentText + ': Rs. ' + empr_Dashboard.formatNumber(arg.value, 0) };
                }
            },
            export: { enabled: false }
        });
    },

    renderDonut: function (selector, items, legendSelector) {
        var $chart = $(selector);
        if (!$chart.length || typeof $chart.dxPieChart !== 'function') {
            return;
        }
        var data = empr_Dashboard.normalizeItems(items).map(function (item, idx) {
            return {
                label: item.label,
                value: item.value,
                color: item.color || empr_Dashboard.chartColors[idx % empr_Dashboard.chartColors.length]
            };
        });
        if ($chart.data('dxPieChart')) {
            $chart.dxPieChart('dispose');
        }
        $chart.dxPieChart({
            dataSource: data,
            type: 'doughnut',
            palette: data.map(function (item) { return item.color; }),
            series: [{
                argumentField: 'label',
                valueField: 'value',
                label: { visible: false }
            }],
            legend: { visible: false },
            tooltip: {
                enabled: true,
                customizeTooltip: function (arg) {
                    return { text: arg.argumentText + ': ' + empr_Dashboard.formatNumber(arg.value, 2) + '%' };
                }
            },
            export: { enabled: false }
        });
        empr_Dashboard.renderLegend(legendSelector, data);
    },

    renderLegend: function (selector, items) {
        var $legend = $(selector);
        if (!$legend.length) {
            return;
        }
        $legend.empty();
        (items || []).forEach(function (item) {
            var pct = empr_Dashboard.formatNumber(item.value, 2);
            $legend.append(
                '<li><i style="background:' + (item.color || empr_Dashboard.barColor) + '"></i><span>' +
                $('<div/>').text(item.label || '').html() +
                '</span><b>' + pct + '%</b></li>'
            );
        });
    },

    renderShopRankTable: function (selector, items) {
        var $table = $(selector);
        if (!$table.length) {
            return;
        }
        var $tbody = $table.find('tbody');
        $tbody.empty();
        var rows = (items || []).map(function (item, idx) {
            return {
                sno: item.sno != null ? item.sno : (item.Sno != null ? item.Sno : (idx + 1)),
                name: item.name != null ? item.name : (item.Name != null ? item.Name : (item.label || item.Label || '')),
                value: parseFloat(item.value != null ? item.value : item.Value) || 0
            };
        });
        if (!rows.length) {
            $tbody.append('<tr><td colspan="3">No data</td></tr>');
            return;
        }
        rows.forEach(function (row) {
            $tbody.append(
                '<tr><td>' + row.sno + '</td><td>' +
                $('<div/>').text(row.name).html() +
                '</td><td>Rs. ' + empr_Dashboard.formatNumber(row.value, 0) + '</td></tr>'
            );
        });
    },

    renderHorizontalBarChart: function (selector, items, options) {
        var $chart = $(selector);
        if (!$chart.length || typeof $chart.dxChart !== 'function') {
            return;
        }
        options = options || {};
        var data = empr_Dashboard.normalizeItems(items);
        if ($chart.data('dxChart')) {
            $chart.dxChart('dispose');
        }
        if (options.fullHeight) {
            $chart.css('height', Math.max(420, data.length * 34));
        }
        $chart.dxChart({
            dataSource: data,
            rotated: true,
            palette: [empr_Dashboard.barColor],
            commonSeriesSettings: {
                argumentField: 'label',
                type: 'bar',
                valueField: 'value',
                cornerRadius: 4,
                label: empr_Dashboard.buildBarLabelOptions({
                    showLabels: true,
                    labelFormat: 'int'
                })
            },
            series: [{ name: 'Stock' }],
            legend: { visible: false },
            argumentAxis: {
                label: {
                    overlappingBehavior: 'hide'
                }
            },
            valueAxis: {
                label: { format: { type: 'fixedPoint', precision: 0 } },
                grid: { color: '#e8eef3' }
            },
            tooltip: {
                enabled: true,
                customizeTooltip: function (arg) {
                    return { text: arg.argumentText + ': ' + empr_Dashboard.formatNumber(arg.value, 0) };
                }
            },
            export: { enabled: false }
        });
    },

    renderLowStockTable: function (selector, items) {
        var $table = $(selector);
        if (!$table.length) {
            return;
        }
        var $tbody = $table.find('tbody');
        $tbody.empty();
        var rows = (items || []).map(function (item) {
            return {
                product: item.product != null ? item.product : (item.Product != null ? item.Product : ''),
                shop: item.shop != null ? item.shop : (item.Shop != null ? item.Shop : ''),
                value: parseFloat(item.value != null ? item.value : item.Value) || 0
            };
        });
        if (!rows.length) {
            $tbody.append('<tr><td colspan="3">No data</td></tr>');
            return;
        }
        rows.forEach(function (row) {
            $tbody.append(
                '<tr><td>' + $('<div/>').text(row.product).html() +
                '</td><td>' + $('<div/>').text(row.shop).html() +
                '</td><td class="dash-cell-negative">' + empr_Dashboard.formatNumber(row.value, 0) + ' pcs</td></tr>'
            );
        });
    },

    renderTopSellingList: function (selector, items) {
        var $list = $(selector);
        if (!$list.length) {
            return;
        }
        $list.empty();
        var rows = (items || []).map(function (item, idx) {
            return {
                sno: item.sno != null ? item.sno : (item.Sno != null ? item.Sno : (idx + 1)),
                name: item.name != null ? item.name : (item.Name != null ? item.Name : ''),
                value: parseFloat(item.value != null ? item.value : item.Value) || 0
            };
        });
        if (!rows.length) {
            $list.append('<li><span>No data</span><b></b></li>');
            return;
        }
        rows.forEach(function (row) {
            $list.append(
                '<li><span>' + row.sno + '. ' + $('<div/>').text(row.name).html() +
                '</span><b>' + empr_Dashboard.formatNumber(row.value, 0) + ' pcs</b></li>'
            );
        });
    },

    renderStockByShopList: function (selector, items) {
        var $list = $(selector);
        if (!$list.length) {
            return;
        }
        $list.empty();
        var rows = empr_Dashboard.normalizeItems(items);
        if (!rows.length) {
            $list.append('<li><span>No data</span><b></b></li>');
            return;
        }
        rows.forEach(function (row) {
            $list.append(
                '<li><span>' + $('<div/>').text(row.label).html() +
                '</span><b>' + empr_Dashboard.formatNumber(row.value, 0) + '</b></li>'
            );
        });
    },

    renderTotalStock: function (payload) {
        var $value = $('#dashTotalStockValue');
        if (!$value.length) {
            return;
        }
        var raw = 0;
        if (payload) {
            raw = payload.value != null ? payload.value : payload.Value;
        }
        var amount = parseFloat(raw);
        if (isNaN(amount)) {
            amount = 0;
        }
        $value.text(empr_Dashboard.formatNumber(amount, 0));
    }
};
