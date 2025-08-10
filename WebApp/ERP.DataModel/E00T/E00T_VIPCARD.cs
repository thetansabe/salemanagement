namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("VIPCARD", Schema = "E00T")]

    public partial class E00T_VIPCARD : BaseDataModel<string>
    {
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
