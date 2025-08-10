namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("VIPCARD_ImportExcel", Schema = "E00T")]

    public partial class E00T_VIPCARD_ImportExcel: BaseDataModel<string>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string CardID { get; set; }

        [StringLength(100)]
        public string CardName { get; set; }

        [StringLength(50)]
        public string CardType { get; set; }

        public DateTime? DateCreate { get; set; }

        public double? Ratio { get; set; }

        public double? Discount { get; set; }

        public bool? NoUse { get; set; }

        [StringLength(50)]
        public string CustName { get; set; }

        public DateTime? BirthDay { get; set; }

        [StringLength(100)]
        public string Address { get; set; }

        [StringLength(50)]
        public string Phone { get; set; }

        public double? DSCongDon { get; set; }

        public double? DiemTichLuy { get; set; }

        public double? DiemTang { get; set; }

        public double? DiemDaSuDung { get; set; }

        public double? DiemConLai { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string SiteID { get; set; }

        [StringLength(500)]
        public string Note { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }
    }
}
