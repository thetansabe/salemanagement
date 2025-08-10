namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Search_KieuDL_DLloc_Ten", Schema = "E00T")]

    public partial class E00T_Search_KieuDL_DLloc_Ten : BaseDataModel<string>
    {
        [StringLength(50)]
        public string TenDKLoc { get; set; }

        [StringLength(50)]
        public string QuyDoi { get; set; }
    }
}
