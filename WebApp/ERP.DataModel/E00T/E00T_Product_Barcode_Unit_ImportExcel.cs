namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Product_Barcode_Unit_ImportExcel", Schema = "E00T")]

    public partial class E00T_Product_Barcode_Unit_ImportExcel : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string ProdID { get; set; }

        [Required]
        [StringLength(300)]
        public string ProdName { get; set; }

        [StringLength(300)]
        public string ProdNameE { get; set; }

        [StringLength(300)]
        public string ProdNameO { get; set; }

        [StringLength(50)]
        public string Sign { get; set; }

        public double? Size { get; set; }

        [StringLength(50)]
        public string Color { get; set; }

        [StringLength(50)]
        public string Weight { get; set; }

        public double? Dimension { get; set; }

        [StringLength(50)]
        public string Position { get; set; }

        [StringLength(50)]
        public string Packing { get; set; }

        [StringLength(300)]
        public string ImagePath { get; set; }

        [StringLength(50)]
        public string ProdCat { get; set; }

        public decimal? ProdClass { get; set; }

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

        public bool? IsUse { get; set; }

        [StringLength(50)]
        public string ProdID2 { get; set; }

        [StringLength(50)]
        public string TaxRate { get; set; }

        public bool? StockReport { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

        [StringLength(50)]
        public string LuxuryTax { get; set; }

        [StringLength(50)]
        public string ImportTax { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string SiteID { get; set; }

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

        public DateTime? DateCreate { get; set; }

        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UnitID { get; set; }

        [StringLength(300)]
        public string UnitName { get; set; }

        public int? Ratio { get; set; }

        [StringLength(300)]
        public string UnitNameE { get; set; }

        [StringLength(300)]
        public string UnitNameO { get; set; }

        public bool? ReportUnit { get; set; }

        [Column(Order = 4)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }
    }
}
