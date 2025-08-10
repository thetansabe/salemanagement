namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("UserPermission_", Schema = "User")]

    public partial class UserPermission_ : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(100)]
        public string UserName { get; set; }

        [Column(Order = 1)]
        [StringLength(100)]
        public string FormName { get; set; }

        [Column(Order = 2)]
        [StringLength(200)]
        public string ControlTabCollection { get; set; }

        public bool? Visible { get; set; }
    }
}
