namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("EVTableName", Schema = "E00T")]
    public partial class E00T_EVTableName : BaseDataModel<string>
    {
        [StringLength(100)]
        public string DienGiai { get; set; }
    }
}
