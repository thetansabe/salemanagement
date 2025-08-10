namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("VIPCARD_TableLog", Schema = "E00T")]

    public partial class E00T_VIPCARD_TableLog : BaseDataModel<Guid>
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
        public string CardID { get; set; }

        [StringLength(100)]
        public string CardName { get; set; }

        [StringLength(50)]
        public string CardType { get; set; }

        public double? Discount { get; set; }

        [StringLength(50)]
        public string CustName { get; set; }

        public DateTime? BirthDay { get; set; }

        public bool? NoUse { get; set; }

        public DateTime? DateCreate { get; set; }

        [StringLength(100)]
        public string Address { get; set; }

        [StringLength(50)]
        public string Phone { get; set; }

        public double? DSCongDon { get; set; }

        public double? Ratio { get; set; }

        public double? DiemTichLuy { get; set; }

        public double? DiemTang { get; set; }

        public double? DiemDaSuDung { get; set; }

        public double? DiemConLai { get; set; }
    }
}
