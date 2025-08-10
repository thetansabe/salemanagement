namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("GioiThieu", Schema = "E00T")]
    public partial class E00T_GioiThieu : BaseDataModel<Guid>
    {
        [StringLength(200)]
        public string CompanyName { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [StringLength(200)]
        public string Phone { get; set; }

        [StringLength(200)]
        public string Email { get; set; }

        [StringLength(200)]
        public string Website { get; set; }

        [StringLength(200)]
        public string TaxCode { get; set; }

        [StringLength(200)]
        public string Note { get; set; }

        [StringLength(1000)]
        public string Introduce { get; set; }

        public int isUnique { get; set; }
    }
}
