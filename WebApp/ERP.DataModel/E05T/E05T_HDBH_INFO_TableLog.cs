namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("HDBH_INFO_TableLog", Schema = "E05T")]

    public partial class E05T_HDBH_INFO_TableLog : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        public DateTime DateLog { get; set; }

        [StringLength(50)]
        public string ActionLog { get; set; }

        [StringLength(50)]
        public string UserLog { get; set; }

        [StringLength(50)]
        public string HostLog { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string ID1 { get; set; }

        [StringLength(50)]
        public string ID2 { get; set; }

        [StringLength(50)]
        public string InvoiceNo { get; set; }

        public DateTime? InvoiceDate { get; set; }

        [StringLength(50)]
        public string InvoiceSerial { get; set; }

        public DateTime? DatePost { get; set; }

        public DateTime? DateCreate { get; set; }

        [StringLength(50)]
        public string CustID { get; set; }

        [StringLength(50)]
        public string EmpID { get; set; }

        [StringLength(50)]
        public string StoreID { get; set; }

        [StringLength(50)]
        public string AffairID { get; set; }

        [StringLength(50)]
        public string TypeID { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

        public int? PaymentTerm { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? Rate { get; set; }

        public double? Discount { get; set; }

        public double? DiscAmount { get; set; }

        public double? DiscAmountVND { get; set; }

        public double? TotalAmount { get; set; }

        public double? TotalAmountVND { get; set; }

        [StringLength(50)]
        public string VAT { get; set; }

        public double? VATAmount { get; set; }

        public double? TotalCost { get; set; }

        public double? TotalCostVND { get; set; }

        public double? TotalPayment { get; set; }

        public double? TotalPaymentVND { get; set; }

        [StringLength(300)]
        public string Note { get; set; }

        [StringLength(50)]
        public string StatusID { get; set; }

        [StringLength(50)]
        public string TK1 { get; set; }

        [StringLength(50)]
        public string TK2 { get; set; }

        [StringLength(50)]
        public string TK3 { get; set; }

        [StringLength(50)]
        public string TK4 { get; set; }

        [StringLength(50)]
        public string TK5 { get; set; }

        [StringLength(50)]
        public string TK6 { get; set; }

        [StringLength(50)]
        public string TK7 { get; set; }

        public bool? EnumerateTax { get; set; }

        public int? StockIssue { get; set; }

        [StringLength(50)]
        public string ReceiveStore { get; set; }

        [StringLength(50)]
        public string EmpID1 { get; set; }

        [StringLength(50)]
        public string EmpID2 { get; set; }

        [StringLength(50)]
        public string EmpID3 { get; set; }

        [StringLength(50)]
        public string EmpID4 { get; set; }

        public bool? Record { get; set; }

        public double? DiscPayment { get; set; }

        public int? XKKM { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [StringLength(50)]
        public string Tel { get; set; }

        [StringLength(200)]
        public string CustName { get; set; }

        [StringLength(50)]
        public string PromotionID { get; set; }

        [StringLength(50)]
        public string MST { get; set; }

        [StringLength(50)]
        public string CardID { get; set; }

        public double? QuantityTotal { get; set; }

        public double? PromotionPercent { get; set; }

        public double? PromotionAmountVND { get; set; }

        public double? CardPercent { get; set; }

        public double? CardAmountVND { get; set; }

        public double? ReturnAmountVND { get; set; }

        public double? CustRemainVND { get; set; }

        public double? CustSurplusVND { get; set; }

        [StringLength(50)]
        public string ReturnID { get; set; }
    }
}
