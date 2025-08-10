namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Search_DoiTuong", Schema = "E00T")]

    public partial class E00T_Search_DoiTuong : BaseDataModel<string>
    {
        [StringLength(50)]
        public string TenDTTK { get; set; }

        [StringLength(100)]
        public string GhiChu { get; set; }
    }
}
