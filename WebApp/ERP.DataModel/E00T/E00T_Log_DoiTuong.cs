namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Log_DoiTuong", Schema = "E00T")]

    public partial class E00T_Log_DoiTuong : BaseDataModel<string>
    {
        [StringLength(50)]
        public string TenDTLog { get; set; }

        [StringLength(100)]
        public string GhiChu { get; set; }
    }
}
