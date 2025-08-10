namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Search_KieuDL_DLloc", Schema = "E00T")]

    public partial class E00T_Search_KieuDL_DLloc : BaseDataModel<string>
    {
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int xtype { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string dkloc { get; set; }
    }
}
