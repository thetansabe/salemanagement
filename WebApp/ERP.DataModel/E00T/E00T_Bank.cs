namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Bank", Schema = "E00T")]
    public partial class E00T_Bank : BaseDataModel<string>
    {
        [StringLength(300)]
        public string BankName { get; set; }

        [StringLength(300)]
        public string BankNameE { get; set; }

        [StringLength(300)]
        public string BankNameO { get; set; }

        [StringLength(50)]
        public string BankNo { get; set; }

        [StringLength(200)]
        public string Branch { get; set; }

        [StringLength(50)]
        public string AccCode { get; set; }

        [StringLength(50)]
        public string Side { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? OP_Rate { get; set; }

        public double? OP_Balance { get; set; }

        public int? Year { get; set; }
    }
}
