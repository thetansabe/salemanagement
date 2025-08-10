namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("INVENTORY", Schema = "E03T")]

    public partial class E03T_INVENTORY : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string ProdID { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string StoreID { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string UnitID { get; set; }

        [Column(Order = 3)]
        [StringLength(50)]
        public string Lot { get; set; }

        public double? CurrQty { get; set; }

        public double? VirtualQty { get; set; }
    }
}
