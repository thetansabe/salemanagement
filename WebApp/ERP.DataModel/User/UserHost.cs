namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("UserHost", Schema = "User")]

    public partial class UserHost : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(100)]
        public string UserName { get; set; }

        [Column(Order = 1)]
        [StringLength(200)]
        public string HostID { get; set; }

        [Required]
        [StringLength(200)]
        public string HostName { get; set; }
    }
}
