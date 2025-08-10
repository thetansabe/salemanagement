namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PXNK_ITEM_TableLog", Schema = "E03T")]

    public partial class E03T_PXNK_ITEM_TableLog : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        public DateTime DateLog { get; set; }

        [StringLength(50)]
        public string ActionLog { get; set; }

        [StringLength(50)]
        public string UserLog { get; set; }

        [StringLength(50)]
        public string HostLog { get; set; }

        [StringLength(50)]
        public string ID1 { get; set; }

        [StringLength(50)]
        public string ProdID { get; set; }

        [StringLength(50)]
        public string UnitID { get; set; }

        public double? Qty { get; set; }

        public double? QtyInv { get; set; }

        public double? Price { get; set; }

        [StringLength(50)]
        public string Lot { get; set; }

        public double? Amount { get; set; }

        [StringLength(50)]
        public string CFactorID { get; set; }

        [StringLength(50)]
        public string GCFactorID { get; set; }

        [StringLength(50)]
        public string FactorID { get; set; }

        [StringLength(50)]
        public string StepID { get; set; }

        [StringLength(50)]
        public string LotDate { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

        [StringLength(50)]
        public string AffairID { get; set; }

        [StringLength(50)]
        public string StoreID { get; set; }

        [StringLength(50)]
        public string DBAcc { get; set; }

        [StringLength(50)]
        public string CRAcc { get; set; }
    }
}
