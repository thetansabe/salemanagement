namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ChangeCode", Schema = "E00T")]
    public partial class E00T_ChangeCode : BaseDataModel<string>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string TableCode { get; set; }

        [StringLength(100)]
        public string TableName { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string ColCode { get; set; }

        [StringLength(100)]
        public string ColName { get; set; }

        public bool? IsRoot { get; set; }

        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Group { get; set; }

        [StringLength(100)]
        public string Info { get; set; }

        [StringLength(100)]
        public string Condition { get; set; }
    }
}
