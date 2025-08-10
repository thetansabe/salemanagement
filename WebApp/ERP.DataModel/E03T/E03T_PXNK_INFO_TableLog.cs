namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PXNK_INFO_TableLog", Schema = "E03T")]

    public partial class E03T_PXNK_INFO_TableLog : BaseDataModel<Guid>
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
        public string ID1 { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string ID2 { get; set; }

        //[Column(TypeName = "smalldatetime")]
        //public DateTime? DateCreate { get; set; }

        //[Column(TypeName = "smalldatetime")]
        //public DateTime? DatePost { get; set; }

        [StringLength(50)]
        public string StatusID { get; set; }

        [StringLength(50)]
        public string TypeID { get; set; }

        [StringLength(50)]
        public string AffairID { get; set; }

        [StringLength(50)]
        public string CustID { get; set; }

        [StringLength(50)]
        public string EmpID { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        [StringLength(50)]
        public string RefID { get; set; }

        public double? Rate { get; set; }

        [StringLength(50)]
        public string StoreIn { get; set; }

        [StringLength(50)]
        public string StoreOut { get; set; }

        [StringLength(50)]
        public string ObjectID { get; set; }

        [StringLength(400)]
        public string Note { get; set; }

        public double? TotalAmount { get; set; }

        [StringLength(1)]
        public string Inout { get; set; }

        [StringLength(50)]
        public string TK1 { get; set; }

        [StringLength(50)]
        public string TK2 { get; set; }

        [StringLength(50)]
        public string TK3 { get; set; }

        [StringLength(50)]
        public string TK4 { get; set; }

        [StringLength(50)]
        public string TK5 { get; set; }
    }
}
