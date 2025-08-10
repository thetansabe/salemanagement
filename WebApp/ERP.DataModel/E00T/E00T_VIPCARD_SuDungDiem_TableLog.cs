namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("VIPCARD_SuDungDiem_TableLog", Schema = "E00T")]

    public partial class E00T_VIPCARD_SuDungDiem_TableLog : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        public DateTime DateLog { get; set; }

        [StringLength(50)]
        public string ActionLog { get; set; }

        [StringLength(50)]
        public string UserLog { get; set; }

        [StringLength(50)]
        public string HostLog { get; set; }

        public DateTime? DateCreate { get; set; }

        [StringLength(50)]
        public string CardID { get; set; }

        public double? DiemSuDung { get; set; }

        [StringLength(200)]
        public string Note { get; set; }
    }
}
