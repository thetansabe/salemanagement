
namespace ERP.DataModel.MasterList
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Data_", Schema = "MasterList")]

    public partial class MasterListData_ : BaseDataModel<string>
    {
        [Column(Order = 0)]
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

        public string? MasterList_Id { get; set; } //can be nullable because have string type

        [ForeignKey(nameof(MasterList_Id))]
        public virtual MasterList_ MasterList_ { get; set; }
    }
}
