namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Cat", Schema = "E00T")]
    public partial class E00T_Cat : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string Code { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(300)]
        public string? Note { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string Type { get; set; }

        [StringLength(50)]
        public string? TK1 { get; set; }

        [StringLength(50)]
        public string? TK2 { get; set; }

        [StringLength(50)]
        public string? TK3 { get; set; }
    }
}
