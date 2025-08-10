namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Form", Schema = "E00T")]
    public partial class E00T_Form : BaseDataModel<Guid>
    {
        [StringLength(200)]
        public string FormName { get; set; }
    }
}
