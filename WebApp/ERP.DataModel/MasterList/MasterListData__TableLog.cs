namespace ERP.DataModel.MasterList
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("TableLog", Schema = "MasterList")]

    public partial class MasterListData__TableLog : BaseDataModel<string>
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
        public string ListID { get; set; }

        [StringLength(255)]
        public string Name_V { get; set; }

        [StringLength(255)]
        public string Name_E { get; set; }

        [StringLength(255)]
        public string Name_O { get; set; }

        [StringLength(255)]
        public string NV1 { get; set; }

        [StringLength(255)]
        public string NV2 { get; set; }

        [StringLength(255)]
        public string NV3 { get; set; }

        [StringLength(255)]
        public string NV4 { get; set; }

        [StringLength(255)]
        public string NV5 { get; set; }

        public DateTime? DT1 { get; set; }

        public DateTime? DT2 { get; set; }

        public DateTime? DT3 { get; set; }

        public DateTime? DT4 { get; set; }

        public DateTime? DT5 { get; set; }

        public int? IN1 { get; set; }

        public int? IN2 { get; set; }

        public int? IN3 { get; set; }

        public int? IN4 { get; set; }

        public int? IN5 { get; set; }

        public double? DC1 { get; set; }

        public double? DC2 { get; set; }

        public double? DC3 { get; set; }

        public double? DC4 { get; set; }

        public double? DC5 { get; set; }

        public bool? BI1 { get; set; }

        public bool? BI2 { get; set; }

        public bool? BI3 { get; set; }

        public bool? BI4 { get; set; }

        public bool? BI5 { get; set; }

        public bool? Dis_Con { get; set; }
    }
}
