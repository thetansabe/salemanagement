namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("HDBH_ITEM_ImportExcel", Schema = "E05T")]

    public partial class E05T_HDBH_ITEM_ImportExcel : BaseDataModel<Guid>
    {
        [Column(Order = 1)]
        [StringLength(50)]
        public string ID1 { get; set; }

        [StringLength(50)]
        public string SiteID { get; set; }

        [StringLength(50)]
        public string ProdID { get; set; }

        [StringLength(50)]
        public string UnitID { get; set; }

        [StringLength(50)]
        public string PosID { get; set; }

        [StringLength(50)]
        public string LotID { get; set; }

        [StringLength(50)]
        public string Lot_Dat { get; set; }

        [StringLength(50)]
        public string StoreID { get; set; }

        public bool? Promotion { get; set; }

        public double? Quantity { get; set; }

        public double? Price { get; set; }

        public int? DiscPayment { get; set; }

        public double? Discount { get; set; }

        public double? DiscAmount { get; set; }

        public double? Amount { get; set; }

        [StringLength(50)]
        public string AffairID { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

        public double? COGS { get; set; }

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
        public string PriceID { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }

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
        public string TypeID { get; set; }

        public int? PaymentTerm { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? Rate { get; set; }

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
    }
}
