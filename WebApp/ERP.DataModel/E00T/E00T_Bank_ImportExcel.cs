namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Bank_ImportExcel", Schema = "E00T")]
    public partial class E00T_Bank_ImportExcel : BaseDataModel<long>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string BankID { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string SiteID { get; set; }

        [Required]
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

        [Column(Order = 2)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }

        [StringLength(50)]
        public string Side { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? OP_Rate { get; set; }

        public double? OP_Balance { get; set; }

        public int? Year { get; set; }
    }
}
