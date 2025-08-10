namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("VoucherType", Schema = "E00T")]

    public partial class E00T_VoucherType : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string Voucher { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string TypeID { get; set; }

        [StringLength(300)]
        public string TypeName { get; set; }

        [StringLength(300)]
        public string TypeNameE { get; set; }

        [StringLength(300)]
        public string TypeNameO { get; set; }

        public bool? Debt { get; set; }

        public bool? XNK { get; set; }

        [StringLength(300)]
        public string TKName { get; set; }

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

        [StringLength(50)]
        public string TK6 { get; set; }

        [StringLength(50)]
        public string TK7 { get; set; }

        public int? RO { get; set; }

        public virtual E00T_Voucher_Info E00T_Voucher_Info { get; set; }

        #nullable enable
        public string? E00T_Voucher_InfoId { get; set; }
    }
}
