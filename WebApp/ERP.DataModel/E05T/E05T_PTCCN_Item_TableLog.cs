namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PTCCN_Item_TableLog", Schema = "E05T")]

    public partial class E05T_PTCCN_Item_TableLog : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        public DateTime DateLog { get; set; }

        [StringLength(50)]
        public string ActionLog { get; set; }

        [StringLength(50)]
        public string UserLog { get; set; }

        [StringLength(50)]
        public string HostLog { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string ID1 { get; set; }

        [Column(Order = 3)]
        [StringLength(50)]
        public string InvoiceNo { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? Rate { get; set; }

        public double? Amount { get; set; }

        public double? AmountVND { get; set; }

        public double? Paid { get; set; }

        public double? PaidVND { get; set; }

        public double? ThisPaid { get; set; }

        public double? ThisPaidVND { get; set; }

        public double? ExchangeDifferent { get; set; }

        public double? DiscPayment { get; set; }

        public DateTime? Datepost { get; set; }
    }
}
