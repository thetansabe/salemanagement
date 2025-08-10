namespace ERP.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Product_ImportExcel", Schema = "E00T")]

    public partial class E00T_Product_ImportExcel: BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }

        [Required]
        [StringLength(100)]
        public string ProdID { get; set; }

        [StringLength(100)]
        public string ProdID2 { get; set; }

        [Required]
        [StringLength(300)]
        public string ProdName { get; set; }

        [StringLength(300)]
        public string ProdNameE { get; set; }

        [StringLength(300)]
        public string ProdNameO { get; set; }

        [StringLength(100)]
        public string Sign { get; set; }

        public bool? Improve { get; set; }

        public bool? Brand { get; set; }

        [StringLength(100)]
        public string ProdClass { get; set; }

        [StringLength(100)]
        public string Size { get; set; }

        [StringLength(100)]
        public string Color { get; set; }

        [StringLength(100)]
        public string Weight { get; set; }

        [StringLength(100)]
        public string Dimension { get; set; }

        [StringLength(100)]
        public string Position { get; set; }

        [StringLength(100)]
        public string Packing { get; set; }

        [StringLength(100)]
        public string ProdCat { get; set; }

        [StringLength(100)]
        public string SupplierID { get; set; }

        [StringLength(200)]
        public string SupplierName { get; set; }

        [StringLength(50)]
        public string Reorder_level { get; set; }

        public double? Unit_Base_Price { get; set; }

        [StringLength(50)]
        public string GL_Ledger_Asset { get; set; }

        [StringLength(50)]
        public string GL_COGS { get; set; }

        [StringLength(50)]
        public string GL_GROSS { get; set; }

        [StringLength(50)]
        public string COGS_Method { get; set; }

        //[Column(TypeName = "image")]
        //public byte[] Image { get; set; }

        [StringLength(300)]
        public string ImagePath { get; set; }

        public bool? IsUse { get; set; }

        public double? CAL_COGS { get; set; }

        public double? CAL_Cost_Price { get; set; }

        public int? StockReport { get; set; }

        public int UnitID { get; set; }

        [StringLength(300)]
        public string UnitName { get; set; }

        [StringLength(300)]
        public string UnitNameE { get; set; }

        [StringLength(300)]
        public string UnitNameO { get; set; }

        public int? Ratio { get; set; }

        public bool? ReportUnit { get; set; }
    }
}
