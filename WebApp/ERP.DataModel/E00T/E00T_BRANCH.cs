namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("BRANCH", Schema = "E00T")]
    public partial class E00T_BRANCH : BaseDataModel<Guid>
    {
        [Required]
        [StringLength(100)]
        public string BranchName { get; set; }

        [StringLength(100)]
        public string BranchNameE { get; set; }

        [StringLength(100)]
        public string Location { get; set; }
    }
}
