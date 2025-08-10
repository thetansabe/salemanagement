namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Search_ToHopDieuKien", Schema = "E00T")]

    public partial class E00T_Search_ToHopDieuKien : BaseDataModel<int>
    {
        public bool? MoNgoac { get; set; }

        [Required]
        [StringLength(50)]
        public string MaTruong { get; set; }

        [Required]
        [StringLength(50)]
        public string DKLoc { get; set; }

        [Required]
        [StringLength(50)]
        public string Val { get; set; }

        public bool? DongNgoac { get; set; }

        [StringLength(50)]
        public string TTKet { get; set; }
    }
}
