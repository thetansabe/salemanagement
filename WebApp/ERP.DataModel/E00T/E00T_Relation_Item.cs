namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Relation_Item", Schema = "E00T")]

    public partial class E00T_Relation_Item : BaseDataModel<string>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string LeftRelation { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string RightRelation { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string Relation { get; set; }
    }
}
