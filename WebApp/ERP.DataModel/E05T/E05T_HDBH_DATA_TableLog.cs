namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("HDBH_DATA_TableLog", Schema = "E05T")]

    public partial class E05T_HDBH_DATA_TableLog : BaseDataModel<Guid>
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
        public string PaymentType { get; set; }

        public double? Amount { get; set; }

        public double? ExchangeRate { get; set; }

        public double? TotalAmount { get; set; }
    }
}
