namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("GioiThieu_CT", Schema = "E00T")]
    public partial class E00T_GioiThieu_CT : BaseDataModel<Guid>
    {
        [StringLength(200)]
        public string ProdName { get; set; }

        [StringLength(200)]
        public string Function { get; set; }

        [StringLength(200)]
        public string Technology { get; set; }

        public double? Price { get; set; }

        [StringLength(400)]
        public string Description { get; set; }
    }
}
