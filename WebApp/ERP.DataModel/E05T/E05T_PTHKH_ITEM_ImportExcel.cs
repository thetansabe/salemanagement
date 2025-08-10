namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PTHKH_ITEM_ImportExcel", Schema = "E05T")]

    public partial class E05T_PTHKH_ITEM_ImportExcel : BaseDataModel<Guid>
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

        public double? Quantity { get; set; }

        public double? Price { get; set; }

        public double? Amount { get; set; }

        [StringLength(50)]
        public string AffairID { get; set; }

        public double? COGS { get; set; }

        [StringLength(50)]
        public string CurrencyID1 { get; set; }

        public double? Rate1 { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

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

        public double? Price2 { get; set; }

        [StringLength(50)]
        public string PriceID { get; set; }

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

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? Rate { get; set; }

        public double? TotalAmount { get; set; }

        public double? TotalAmountVND { get; set; }

        [StringLength(50)]
        public string VAT { get; set; }

        public double? VATAmount { get; set; }

        public double? TotalPayment { get; set; }

        public double? TotalPaymentVND { get; set; }

        [StringLength(300)]
        public string Note { get; set; }

        [StringLength(50)]
        public string StatusID { get; set; }

        public bool? EnumerateTax { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }
    }
}
