namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("OpeningAccount", Schema = "E00T")]

    public partial class E00T_OpeningAccount : BaseDataModel<string>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string AccCode { get; set; }

        [StringLength(50)]
        public string AccType { get; set; }

        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Year { get; set; }

        public double? CRBalanceYear { get; set; }

        public double? DBBalanceYear { get; set; }

        public double? CRBalanceOP { get; set; }

        public double? DBBalanceOP { get; set; }

        public int? Month { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? Rate { get; set; }
    }
}
