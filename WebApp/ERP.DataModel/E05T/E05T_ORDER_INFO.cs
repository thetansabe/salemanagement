namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ORDER_INFO", Schema = "E05T")]

    public partial class E05T_ORDER_INFO : BaseDataModel<Guid>
    {
        [Required]
        [StringLength(50)]
        public string ID2 { get; set; }

        public DateTime? DateCreate { get; set; }

        [StringLength(50)]
        public string CustID { get; set; }

        [StringLength(50)]
        public string EmpID { get; set; }

        [StringLength(50)]
        public string AffairID { get; set; }

        [StringLength(50)]
        public string TypeID { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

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

        public double? TotalPayment { get; set; }

        public double? TotalPaymentVND { get; set; }

        [StringLength(300)]
        public string Note { get; set; }

        public int? Property { get; set; }

        public bool? Approved { get; set; }

        [StringLength(50)]
        public string StatusID { get; set; }

        public DateTime? DateDelivery { get; set; }

        [StringLength(50)]
        public string EmpID1 { get; set; }

        [StringLength(50)]
        public string EmpID2 { get; set; }

        [StringLength(50)]
        public string StatusFinish { get; set; }

        public bool? IsFinish { get; set; }

        [StringLength(50)]
        public string StoreID { get; set; }
    }
}
