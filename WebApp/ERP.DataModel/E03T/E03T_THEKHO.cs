namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("THEKHO", Schema = "E03T")]

    public partial class E03T_THEKHO : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string ID1 { get; set; }

        public DateTime DateCreate { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string Module { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string UnitID { get; set; }

        [StringLength(400)]
        public string Note { get; set; }

        [StringLength(50)]
        public string StoreIn { get; set; }

        [StringLength(50)]
        public string StoreOut { get; set; }

        [Column(Order = 3)]
        [StringLength(50)]
        public string ProdID { get; set; }

        public double? Qty { get; set; }

        public double? Price { get; set; }

        public double? TotalAmount { get; set; }

        [StringLength(50)]
        public string Lot { get; set; }

        [Column(Order = 4)]
        [StringLength(1)]
        public string Inout { get; set; }

        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }
    }
}
