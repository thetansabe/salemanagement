namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("BRANCH_ImportExcel", Schema = "E00T")]
    public partial class E00T_BRANCH_ImportExcel : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string ID1 { get; set; }

        [Required]
        [StringLength(100)]
        public string BranchName { get; set; }

        [StringLength(100)]
        public string BranchNameE { get; set; }

        [StringLength(100)]
        public string Location { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string SiteID { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }
    }
}
