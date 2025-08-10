namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Setup_Help", Schema = "E00T")]

    public partial class E00T_Setup_Help : BaseDataModel<string>
    {
        [StringLength(300)]
        public string FileVideo { get; set; }

        [StringLength(300)]
        public string FileHuongDan { get; set; }
    }
}
