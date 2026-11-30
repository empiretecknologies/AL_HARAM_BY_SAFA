using System.Collections.Generic;

namespace Empire_ERP.Core.Entities
{
    public class FbrRequestWrapper
    {
        public string? Url { get; set; }
        public string? Token { get; set; }
        public FbrInvoiceModel? Payload { get; set; }
    }
    public class FbrInvoiceModel
    {
        public string? InvoiceNumber { get; set; }
        public int? POSID { get; set; }
        public string? USIN { get; set; }
        public string? DateTime { get; set; }

        public string? BuyerNTN { get; set; }
        public string? BuyerCNIC { get; set; }
        public string? BuyerName { get; set; }
        public string? BuyerPhoneNumber { get; set; }

        public decimal? TotalBillAmount { get; set; }
        public decimal? TotalQuantity { get; set; }
        public decimal? TotalSaleValue { get; set; }
        public decimal? TotalTaxCharged { get; set; }

        public decimal? Discount { get; set; }
        public decimal? FurtherTax { get; set; }

        public int? PaymentMode { get; set; }
        public string? RefUSIN { get; set; }
        public int? InvoiceType { get; set; }

        public List<FbrItemModel> Items { get; set; }
    }

    public class FbrItemModel
    {
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public decimal? Quantity { get; set; }
        public string? PCTCode { get; set; }
        public decimal? TaxRate { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TaxCharged { get; set; }
        public decimal? Discount { get; set; }
        public decimal? FurtherTax { get; set; }

        public int? InvoiceType { get; set; }
        public string? RefUSIN { get; set; }
    }
}
