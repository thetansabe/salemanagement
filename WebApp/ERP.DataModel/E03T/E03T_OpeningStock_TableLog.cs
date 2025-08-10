namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("OpeningStock_TableLog", Schema = "E03T")]

    public partial class E03T_OpeningStock_TableLog : BaseDataModel<Guid>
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
        public string StoreID { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string ProdID { get; set; }

        [Column(Order = 3)]
        [StringLength(50)]
        public string UnitID { get; set; }

        public double? Qty { get; set; }

        public double? Price { get; set; }

        public double? Amount { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? Rate { get; set; }
    }
}
