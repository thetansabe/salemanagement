namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PriceTable_Item", Schema = "E00T")]

    public partial class E00T_PriceTable_Item : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string PriceID { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string ProdID { get; set; }

        public int? VAT { get; set; }

        public double? Price1 { get; set; }

        public double? Price2 { get; set; }

        public double? Price3 { get; set; }

        public double? Discount { get; set; }

        public double? DisPayment { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string UnitID { get; set; }

        public bool? AllowEdit { get; set; }

        [Column(Order = 3)]
        [StringLength(50)]
        public string CurrencyID { get; set; }
    }
}
