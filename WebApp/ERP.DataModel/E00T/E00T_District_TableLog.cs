namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("District_TableLog", Schema = "E00T")]
    public partial class E00T_District_TableLog : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        public DateTime DateLog { get; set; }

        [StringLength(50)]
        public string ActionLog { get; set; }

        [StringLength(50)]
        public string UserLog { get; set; }

        [StringLength(50)]
        public string HostLog { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string DistrictCode { get; set; }

        [StringLength(300)]
        public string DistrictName { get; set; }

        [StringLength(50)]
        public string ProvinceCode { get; set; }

        [StringLength(300)]
        public string DistrictNameE { get; set; }

        [StringLength(300)]
        public string DistrictNameO { get; set; }
    }
}
