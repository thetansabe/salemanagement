namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("UserPermission__TableLog", Schema = "User")]

    public partial class UserPermission__TableLog : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        public DateTime DateLog { get; set; }

        [StringLength(50)]
        public string ActionLog { get; set; }

        [StringLength(50)]
        public string UserLog { get; set; }

        [StringLength(50)]
        public string HostLog { get; set; }

        [Column(Order = 1)]
        [StringLength(100)]
        public string UserName { get; set; }

        [Column(Order = 2)]
        [StringLength(100)]
        public string FormName { get; set; }

        [Column(Order = 3)]
        [StringLength(200)]
        public string ControlTabCollection { get; set; }

        public bool? Visible { get; set; }
    }
}
