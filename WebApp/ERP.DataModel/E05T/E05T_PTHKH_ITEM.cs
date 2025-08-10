namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PTHKH_ITEM", Schema = "E05T")]

    public partial class E05T_PTHKH_ITEM : BaseDataModel<Guid>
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

        public double? Quantity { get; set; }

        public int? VAT { get; set; }

        public double? VATAmount { get; set; }

        public double? Price { get; set; }

        public double? PriceNoVAT { get; set; }

        public double? Amount { get; set; }

        public double? Discount { get; set; }

        public double? DiscAmount { get; set; }

        [StringLength(50)]
        public string AffairID { get; set; }

        public double? COGS { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? Rate { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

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

        public double? Price2 { get; set; }

        [StringLength(50)]
        public string PriceID { get; set; }

        public virtual E05T_PTHKH_INFO E05T_PTHKH_INFO { get; set; }


        //wil set IsRequired(false) in fluent API(configuration file)
        //still must mark ? to use in fluent API
        public Guid? E05T_PTHKH_INFOId { get; set; }
    }
}
