namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PhieuDieuChuyenCN_Item", Schema = "E05T")]

    public partial class E05T_PhieuDieuChuyenCN_Item : BaseDataModel<Guid>
    {
        [Required]
        [StringLength(50)]
        public string ID1 { get; set; }

        [StringLength(50)]
        public string PartnerID { get; set; }

        [StringLength(50)]
        public string AccCode { get; set; }

        public double? DR_Amount { get; set; }

        public double? CR_Amount { get; set; }

        [StringLength(50)]
        public string LiabType { get; set; }
    }
}
