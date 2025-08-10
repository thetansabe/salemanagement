namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Account_ImportExcel", Schema = "E00T")]
    public partial class E00T_Account_ImportExcel : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string AccCode { get; set; }

        [StringLength(300)]
        public string AccName { get; set; }

        [StringLength(300)]
        public string AccNameE { get; set; }

        [StringLength(300)]
        public string AccNameO { get; set; }

        [StringLength(50)]
        public string AccType { get; set; }

        public int? Level { get; set; }

        public bool? HavePartner { get; set; }

        [StringLength(50)]
        public string PartnerType { get; set; }

        public bool? IsHeader { get; set; }

        [StringLength(50)]
        public string HeaderAcc { get; set; }

        public bool? IsDebAcc { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        [StringLength(50)]
        public string DBMethod { get; set; }

        [StringLength(50)]
        public string CRMethod { get; set; }

        public bool? ExDif { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string SiteID { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }
    }
}
