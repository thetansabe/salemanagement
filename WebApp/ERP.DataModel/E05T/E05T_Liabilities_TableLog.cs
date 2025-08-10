namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Liabilities_TableLog", Schema = "E05T")]

    public partial class E05T_Liabilities_TableLog : BaseDataModel<Guid>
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
        public string VoucherID { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string PartnerID { get; set; }

        public DateTime? DatePost { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? Rate { get; set; }

        public double? Amount { get; set; }

        public double? AmountVND { get; set; }

        public double? Prepaid { get; set; }

        public double? PrepaidVND { get; set; }

        public double? Paid { get; set; }

        public double? PaidVND { get; set; }

        public double? Remain { get; set; }

        public double? RemainVND { get; set; }

        [StringLength(50)]
        public string LiabilitiesType { get; set; }

        public double? ExchangeDifferent { get; set; }

        [StringLength(50)]
        public string NC { get; set; }

        [StringLength(50)]
        public string AccCode { get; set; }

        public bool? Finish { get; set; }

        public bool? IsOpening { get; set; }

        public double? DiscPayment { get; set; }
    }
}
