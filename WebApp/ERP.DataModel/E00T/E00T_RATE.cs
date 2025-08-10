namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("RATE", Schema = "E00T")]

    public partial class E00T_RATE : BaseDataModel<long>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string CurrencyID { get; set; }

        [Column(Order = 1)]
        public DateTime DateCreate { get; set; }

        public double Rate { get; set; }
    }
}
