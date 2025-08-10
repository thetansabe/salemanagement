namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("EVFieldName", Schema = "E00T")]
    public partial class E00T_EVFieldName : BaseDataModel<string>
    {
        [Column(Order = 0)]
        [StringLength(100)]
        public string Tablename { get; set; }

        [Column(Order = 1)]
        [StringLength(100)]
        public string FieldName { get; set; }

        [StringLength(100)]
        public string DienGiai { get; set; }
    }
}
