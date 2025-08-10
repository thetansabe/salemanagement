namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PriceTablePO_INFO", Schema = "E00T")]

    public partial class E00T_PriceTablePO_INFO : BaseDataModel<string>
    {
        [StringLength(200)]
        public string PriceName { get; set; }

        [StringLength(200)]
        public string PriceNameE { get; set; }

        [StringLength(200)]
        public string PriceNameO { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public bool? Default { get; set; }

        public bool? NoUse { get; set; }

        [StringLength(50)]
        public string PriceDefault { get; set; }

        public bool? AllowEdit { get; set; }
    }
}
