namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Liab_Month", Schema = "E05T")]

    public partial class E05T_Liab_Month : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Month { get; set; }

        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Year { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string PartnerID { get; set; }

        [Column(Order = 3)]
        [StringLength(50)]
        public string AccCode { get; set; }

        [StringLength(50)]
        public string LiabType { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        public double? OP_DB { get; set; }

        public double? OP_CR { get; set; }

        public double? AR_DB { get; set; }

        public double? AR_CR { get; set; }

        public double? CL_DB { get; set; }

        public double? CL_CR { get; set; }
    }
}
