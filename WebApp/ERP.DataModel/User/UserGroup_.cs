namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("UserGroup_", Schema = "User")]

    public partial class UserGroup_ : BaseDataModel<int>
    {
        [StringLength(50)]
        public string TenNhom { get; set; }
    }
}
