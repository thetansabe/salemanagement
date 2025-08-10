namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("District", Schema = "E00T")]
    public partial class E00T_District : BaseDataModel<Guid>
    {
        public new long CreatedBy { get; set; }
        //public new DateTime? CreatedDate { get; set; }
        public new DateTime? CreatedDate { get=>base.CreatedDate;}
        [StringLength(300)]
        public string DistrictName { get; set; }

        [StringLength(300)]
        public string DistrictNameE { get; set; }

        [StringLength(300)]
        public string DistrictNameO { get; set; }

        // Foreign key
        [StringLength(50)]
        public string ProvinceCode { get; set; }

        [ForeignKey(nameof(ProvinceCode))]
        public virtual E00T_Province E00T_Province { get; set; }
    }
}
