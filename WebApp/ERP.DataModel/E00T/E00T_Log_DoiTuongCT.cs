namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Log_DoiTuongCT", Schema = "E00T")]

    public partial class E00T_Log_DoiTuongCT : BaseDataModel<string>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string MaDTLog { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string TableName { get; set; }

        [StringLength(100)]
        public string DienGiai { get; set; }

        public bool? GhiLog { get; set; }

        [StringLength(1000)]
        public string Condition { get; set; }

        public int? iIndex { get; set; }
    }
}
