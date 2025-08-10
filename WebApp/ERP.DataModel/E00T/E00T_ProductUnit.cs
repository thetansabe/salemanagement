namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ProductUnit", Schema = "E00T")]

    public partial class E00T_ProductUnit : BaseDataModel<Guid>
    {
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UnitID { get; set; }

        [StringLength(300)]
        public string UnitName { get; set; }

        public int? Ratio { get; set; }

        [StringLength(300)]
        public string UnitNameE { get; set; }

        [StringLength(300)]
        public string UnitNameO { get; set; }

        public bool? ReportUnit { get; set; }

        public virtual E00T_Product E00T_Product { get; set; }

        #nullable enable
        [Column(Order = 0)]
        public Guid? ProdId { get; set; } //khóa ngoại


    }
}
