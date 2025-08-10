namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Search_KieuDL", Schema = "E00T")]

    public partial class E00T_Search_KieuDL : BaseDataModel<int>
    {
        [StringLength(50)]
        public string TenKieu { get; set; }
    }
}
