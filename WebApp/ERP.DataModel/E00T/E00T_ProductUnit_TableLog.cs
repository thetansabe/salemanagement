namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ProductUnit_TableLog", Schema = "E00T")]

    public partial class E00T_ProductUnit_TableLog : BaseDataModel<Guid>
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
        public string ProdID { get; set; }

        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UnitID { get; set; }

        [StringLength(300)]
        public string UnitName { get; set; }

        public int? Ratio { get; set; }

        [StringLength(300)]
        public string UnitNameE { get; set; }

        [StringLength(300)]
        public string UnitNameO { get; set; }

        public bool? ReportUnit { get; set; }
    }
}
