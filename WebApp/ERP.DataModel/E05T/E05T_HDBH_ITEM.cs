namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Diagnostics.CodeAnalysis;

    [Table("HDBH_ITEM", Schema = "E05T")]

    public partial class E05T_HDBH_ITEM : BaseDataModel<Guid>
    {
        [Required]
        [StringLength(50)]
        public string ID1 { get; set; }

        [Required]
        [StringLength(50)]
        public string ProdID { get; set; }

        [Required]
        [StringLength(50)]
        public string UnitID { get; set; }

        [StringLength(50)]
        public string PosID { get; set; }

        [StringLength(50)]
        public string LotID { get; set; }

        [StringLength(50)]
        public string Lot_Dat { get; set; }

        [StringLength(50)]
        public string StoreID { get; set; }

        public bool? Promotion { get; set; }

        public double? Quantity { get; set; }

        public int? VAT { get; set; }

        public double? VATAmount { get; set; }

        public double? Price { get; set; }

        public double? PriceNoVAT { get; set; }

        public int? DiscPayment { get; set; }

        public double? Discount { get; set; }

        public double? DiscAmount { get; set; }

        public double? Amount { get; set; }

        public double? AmountNoVAT { get; set; }

        [StringLength(50)]
        public string AffairID { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

        public double? COGS { get; set; }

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

        [StringLength(50)]
        public string PriceID { get; set; }

        //change to fix migration error on delete set null
        //why configuration over convention failed to get E05T_HDBH_INFOId nullable
        //Guid
        [ForeignKey("E05T_HDBH_INFOId")]

        public virtual E05T_HDBH_INFO E05T_HDBH_INFO { get; set; }

        #nullable enable
        public Guid? E05T_HDBH_INFOId { get; set; }
    }
}
