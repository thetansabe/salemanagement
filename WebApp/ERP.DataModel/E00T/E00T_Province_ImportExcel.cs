namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Province_ImportExcel", Schema = "E00T")]

    public partial class E00T_Province_ImportExcel : BaseDataModel<string>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string ProvinceCode { get; set; }

        [Required]
        [StringLength(300)]
        public string ProvinceName { get; set; }

        [StringLength(50)]
        public string AreaCode { get; set; }

        [StringLength(300)]
        public string ProvinceNameE { get; set; }

        [StringLength(300)]
        public string ProvinceNameO { get; set; }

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
