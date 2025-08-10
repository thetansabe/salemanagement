namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Voucher_Item", Schema = "E00T")]

    public partial class E00T_Voucher_Item : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string Voucher { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string Key { get; set; }

        [StringLength(50)]
        public string Value { get; set; }

        [StringLength(400)]
        public string Note { get; set; }

        public int? RO { get; set; }

        public virtual E00T_Voucher_Info E00T_Voucher_Info { get; set; }

        #nullable enable
        public string? E00T_Voucher_InfoId { get; set; }
    }
}
