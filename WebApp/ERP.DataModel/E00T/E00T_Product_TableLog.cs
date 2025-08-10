namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Product_TableLog", Schema = "E00T")]

    public partial class E00T_Product_TableLog : BaseDataModel<Guid>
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
        public string ProdID { get; set; }

        [Column(Order = 2)]
        [StringLength(300)]
        public string ProdName { get; set; }

        [StringLength(300)]
        public string ProdNameE { get; set; }

        [StringLength(300)]
        public string ProdNameO { get; set; }

        [StringLength(50)]
        public string Sign { get; set; }

        public bool? Improve { get; set; }

        public bool? Brand { get; set; }

        [StringLength(50)]
        public string Size { get; set; }

        [StringLength(50)]
        public string Color { get; set; }

        [StringLength(50)]
        public string Weight { get; set; }

        [StringLength(50)]
        public string Dimension { get; set; }

        [StringLength(50)]
        public string Position { get; set; }

        [StringLength(50)]
        public string Packing { get; set; }

        //[Column(TypeName = "image")]
        //public byte[] Image { get; set; }

        [StringLength(300)]
        public string ImagePath { get; set; }

        [StringLength(50)]
        public string ProdCat { get; set; }

        [StringLength(50)]
        public string ProdClass { get; set; }

        [StringLength(50)]
        public string SupplierID { get; set; }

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

        public int? IsUse { get; set; }

        public double? CAL_COGS { get; set; }

        public double? CAL_Cost_Price { get; set; }

        public int? StockReport { get; set; }

        [StringLength(50)]
        public string ProdID2 { get; set; }

        [StringLength(50)]
        public string UnitIDInfo { get; set; }

        public DateTime? DateCreate { get; set; }

        public DateTime? DateExpiration { get; set; }

        [StringLength(100)]
        public string Note { get; set; }
    }
}
