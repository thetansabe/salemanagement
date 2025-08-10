namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Search_ToanTuKet", Schema = "E00T")]

    public partial class E00T_Search_ToanTuKet : BaseDataModel<string>
    {
        [StringLength(50)]
        public string DienGiai { get; set; }
    }
}
