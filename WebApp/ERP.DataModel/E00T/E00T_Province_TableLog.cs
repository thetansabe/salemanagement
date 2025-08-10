namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Province_TableLog", Schema = "E00T")]

    public partial class E00T_Province_TableLog : BaseDataModel<string>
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
        public string ProvinceCode { get; set; }

        [StringLength(300)]
        public string ProvinceName { get; set; }

        [StringLength(50)]
        public string AreaCode { get; set; }

        [StringLength(300)]
        public string ProvinceNameE { get; set; }

        [StringLength(300)]
        public string ProvinceNameO { get; set; }
    }
}
