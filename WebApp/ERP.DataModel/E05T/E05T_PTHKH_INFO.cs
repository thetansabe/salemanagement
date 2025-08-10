namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PTHKH_INFO", Schema = "E05T")]

    public partial class E05T_PTHKH_INFO : BaseDataModel<Guid>
    {
        public E05T_PTHKH_INFO()
        {
            E05T_PTHKH_ITEM = new HashSet<E05T_PTHKH_ITEM>();
        }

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

        public bool? EnumerateTax { get; set; }

        public double? QuantityTotal { get; set; }

        public double? Discount { get; set; }

        public double? DiscAmount { get; set; }

        public double? DiscAmountVND { get; set; }

        public virtual ICollection<E05T_PTHKH_ITEM> E05T_PTHKH_ITEM { get; set; }
    }
}
