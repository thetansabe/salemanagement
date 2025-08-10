namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Liabilities_OP", Schema = "E05T")]

    public partial class E05T_Liabilities_OP : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string PartnerID { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string CurrencyID { get; set; }

        public int? Rate { get; set; }

        public double? Amount { get; set; }

        public double? AmountVND { get; set; }

        [StringLength(50)]
        public string NC { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string LiabilitiesType { get; set; }
    }
}
