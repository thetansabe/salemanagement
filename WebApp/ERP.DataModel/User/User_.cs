namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("User_", Schema = "User")]

    public partial class User_ : BaseDataModel<string>
    {
        [StringLength(500)]
        public string Password { get; set; }

        public int? GroupID { get; set; }
    }
}
