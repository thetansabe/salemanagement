namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PTCCN_Info_TableLog", Schema = "E05T")]

    public partial class E05T_PTCCN_Info_TableLog : BaseDataModel<Guid>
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

        [Column(Order = 2)]
        [StringLength(50)]
        public string ID2 { get; set; }

        public DateTime? DatePost { get; set; }

        [StringLength(50)]
        public string InvoiceNo { get; set; }

        [StringLength(50)]
        public string InvoiceSerial { get; set; }

        public DateTime? InvoiceDate { get; set; }

        [StringLength(50)]
        public string InvoiceTaxRate { get; set; }

        public bool? EnumerateTax { get; set; }

        public DateTime? DateCreate { get; set; }

        [StringLength(50)]
        public string CustID { get; set; }

        [StringLength(50)]
        public string EmpID { get; set; }

        [StringLength(50)]
        public string AffairID { get; set; }

        public bool? IsReceive { get; set; }

        [StringLength(50)]
        public string TypeID { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? Rate { get; set; }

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
        public string EmpID1 { get; set; }

        [StringLength(50)]
        public string EmpID2 { get; set; }

        [StringLength(200)]
        public string Payer { get; set; }

        [StringLength(300)]
        public string Address { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; }

        [StringLength(50)]
        public string BankID { get; set; }
    }
}
