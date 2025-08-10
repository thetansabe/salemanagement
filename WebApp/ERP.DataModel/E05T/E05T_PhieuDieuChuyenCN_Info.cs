namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PhieuDieuChuyenCN_Info", Schema = "E05T")]

    public partial class E05T_PhieuDieuChuyenCN_Info : BaseDataModel<Guid>
    {
        [StringLength(50)]
        public string ID2 { get; set; }

        public DateTime? DatePost { get; set; }

        public DateTime? DateCreate { get; set; }

        [StringLength(50)]
        public string EmpID { get; set; }

        [StringLength(50)]
        public string TypeID { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        [StringLength(50)]
        public string StatusID { get; set; }

        public double? Rate { get; set; }

        [StringLength(300)]
        public string Note { get; set; }
    }
}
