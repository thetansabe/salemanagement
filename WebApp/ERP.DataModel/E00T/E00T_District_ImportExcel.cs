namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("District_ImportExcel", Schema = "E00T")]
    public partial class E00T_District_ImportExcel : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string DistrictCode { get; set; }

        [Required]
        [StringLength(300)]
        public string DistrictName { get; set; }

        [StringLength(50)]
        public string ProvinceCode { get; set; }

        [StringLength(300)]
        public string DistrictNameE { get; set; }

        [StringLength(300)]
        public string DistrictNameO { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }

        [Column(Order = 3)]
        [StringLength(50)]
        public string SiteID { get; set; }
    }
}
