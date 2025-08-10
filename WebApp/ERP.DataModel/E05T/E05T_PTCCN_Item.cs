namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PTCCN_Item", Schema = "E05T")]

    public partial class E05T_PTCCN_Item : BaseDataModel<Guid>
    {
        [Required]
        [StringLength(50)]
        public string ID1 { get; set; }

        [Required]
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

        //change to fix migration error on delete set null
        //why configuration over convention failed to get E05T_PTCCN_InfoId nullable
        //Guid

        [ForeignKey("E05T_PTCCN_InfoId")]
        public virtual E05T_PTCCN_Info E05T_PTCCN_Info { get; set; }
        #nullable enable
        public Guid? E05T_PTCCN_InfoId { get; set; }
    }
}
