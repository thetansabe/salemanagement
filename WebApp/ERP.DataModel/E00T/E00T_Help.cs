namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Help", Schema = "E00T")]
    public partial class E00T_Help : BaseDataModel<Guid>
    {
        [StringLength(4000)]
        public string HuongDan { get; set; }

        [StringLength(4000)]
        public string KinhNghiem { get; set; }
    }
}
