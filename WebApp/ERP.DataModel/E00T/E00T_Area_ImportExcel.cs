namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Area_ImportExcel", Schema = "E00T")]
    public partial class E00T_Area_ImportExcel: BaseDataModel<long>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string AreaCode { get; set; }

        [StringLength(300)]
        public string AreaName { get; set; }

        [StringLength(300)]
        public string AreaNameE { get; set; }

        [StringLength(300)]
        public string AreaNameO { get; set; }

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
