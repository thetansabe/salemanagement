namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Product_BarCode_ImportExcel", Schema = "E00T")]

    public partial class E00T_Product_BarCode_ImportExcel : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string SiteID { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string ProdID { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string BarCode { get; set; }

        [StringLength(50)]
        public string NV1 { get; set; }

        [StringLength(50)]
        public string NV2 { get; set; }

        [StringLength(50)]
        public string NV3 { get; set; }

        [StringLength(50)]
        public string NV4 { get; set; }

        [StringLength(50)]
        public string NV5 { get; set; }

        public double? F1 { get; set; }

        public double? F2 { get; set; }

        public double? F3 { get; set; }

        public DateTime? D1 { get; set; }

        public DateTime? D2 { get; set; }

        [Column(Order = 3)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }
    }
}
