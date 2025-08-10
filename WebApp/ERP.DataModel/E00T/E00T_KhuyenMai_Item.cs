namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("KhuyenMai_Item", Schema = "E00T")]

    public partial class E00T_KhuyenMai_Item : BaseDataModel<Guid>
    {
        public long ID { get; set; }

        [Required]
        [StringLength(50)]
        public string ID1 { get; set; }

        [StringLength(300)]
        public string Item { get; set; }

        public int? Type { get; set; }

        [StringLength(50)]
        public string ProdID { get; set; }

        [StringLength(50)]
        public string UnitID { get; set; }

        public double? Qty { get; set; }

        public bool? IsPromotion { get; set; }

        public double? FromValue { get; set; }

        public double? ToValue { get; set; }

        public bool? IsPercentDis { get; set; }

        public int? PercentDis { get; set; }

        public bool? IsAmount { get; set; }

        public double? Amount { get; set; }

        [StringLength(300)]
        public string Note { get; set; }
    }
}
