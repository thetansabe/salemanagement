namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PXNK_ITEM_ImportExcel", Schema = "E03T")]

    public partial class E03T_PXNK_ITEM_ImportExcel : BaseDataModel<Guid>
    {
        [Column(Order = 1)]
        [StringLength(50)]
        public string ID1 { get; set; }

        [StringLength(50)]
        public string SiteID { get; set; }

        [StringLength(50)]
        public string ProdID { get; set; }

        [StringLength(50)]
        public string UnitID { get; set; }

        public double? Qty { get; set; }

        public double? QtyInv { get; set; }

        public double? Price { get; set; }

        [StringLength(50)]
        public string Lot { get; set; }

        public double? Amount { get; set; }

        [StringLength(50)]
        public string CFactorID { get; set; }

        [StringLength(50)]
        public string GCFactorID { get; set; }

        [StringLength(50)]
        public string FactorID { get; set; }

        [StringLength(50)]
        public string StepID { get; set; }

        [StringLength(50)]
        public string LotDate { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

        [StringLength(50)]
        public string AffairID { get; set; }

        [StringLength(50)]
        public string StoreID { get; set; }

        [StringLength(50)]
        public string DBAcc { get; set; }

        [StringLength(50)]
        public string CRAcc { get; set; }

        [StringLength(50)]
        public string ID2 { get; set; }

        //[Column(TypeName = "smalldatetime")]
        //public DateTime? DateCreate { get; set; }

        //[Column(TypeName = "smalldatetime")]
        //public DateTime? DatePost { get; set; }

        [StringLength(50)]
        public string StatusID { get; set; }

        [StringLength(50)]
        public string TypeID { get; set; }

        [StringLength(50)]
        public string CustID { get; set; }

        [StringLength(50)]
        public string EmpID { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? Rate { get; set; }

        [StringLength(50)]
        public string StoreIn { get; set; }

        [StringLength(50)]
        public string StoreOut { get; set; }

        [StringLength(50)]
        public string ObjectID { get; set; }

        [StringLength(400)]
        public string Note { get; set; }

        public double? TotalAmount { get; set; }

        [StringLength(1)]
        public string Inout { get; set; }

        [StringLength(50)]
        public string TK1 { get; set; }

        [StringLength(50)]
        public string TK2 { get; set; }

        [StringLength(50)]
        public string TK3 { get; set; }

        [StringLength(50)]
        public string TK4 { get; set; }

        [StringLength(50)]
        public string TK5 { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }
    }
}
