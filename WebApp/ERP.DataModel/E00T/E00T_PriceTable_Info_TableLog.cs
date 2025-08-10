namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PriceTable_Info_TableLog", Schema = "E00T")]

    public partial class E00T_PriceTable_Info_TableLog : BaseDataModel<Guid>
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
        public string PriceID { get; set; }

        [StringLength(200)]
        public string PriceName { get; set; }

        [StringLength(200)]
        public string PriceNameE { get; set; }

        [StringLength(200)]
        public string PriceNameO { get; set; }

        [StringLength(50)]
        public string ProdCat { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public bool? Default { get; set; }

        public bool? NoUse { get; set; }

        [StringLength(50)]
        public string PriceDefault { get; set; }

        public bool? AllowEdit { get; set; }

        public bool? VAT { get; set; }

        [StringLength(2000)]
        public string ApplyCustKind { get; set; }
    }
}
