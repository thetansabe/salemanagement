namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Voucher_Info", Schema = "E00T")]

    public partial class E00T_Voucher_Info : BaseDataModel<string>
    {
        public E00T_Voucher_Info()
        {
            E00T_Voucher_Item = new HashSet<E00T_Voucher_Item>();
            E00T_VoucherType = new HashSet<E00T_VoucherType>();
        }

        [StringLength(300)]
        public string VoucherName { get; set; }

        public int? RO { get; set; }

        public virtual ICollection<E00T_Voucher_Item> E00T_Voucher_Item { get; set; }

        public virtual ICollection<E00T_VoucherType> E00T_VoucherType { get; set; }
    }
}
