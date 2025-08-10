namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ORDER_ITEM", Schema = "E05T")]

    public partial class E05T_ORDER_ITEM : BaseDataModel<Guid>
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
        public string LotID { get; set; }

        [StringLength(50)]
        public string Lot_Dat { get; set; }

        public double? Qty { get; set; }

        public double? QtyReceived { get; set; }

        public double? Price { get; set; }

        public double? Discount { get; set; }

        public double? DiscAmount { get; set; }

        public double? Amount { get; set; }

        public DateTime? DateDelivery { get; set; }

        [StringLength(50)]
        public string AffairID { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

        [StringLength(50)]
        public string PriceID { get; set; }

        public bool? Promotion { get; set; }
    }
}
