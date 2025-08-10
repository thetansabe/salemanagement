namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Cat_ImportExcel", Schema = "E00T")]
    public partial class E00T_Cat_ImportExcel : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string Code { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(300)]
        public string Note { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string Type { get; set; }

        [StringLength(50)]
        public string TK1 { get; set; }

        [StringLength(50)]
        public string TK2 { get; set; }

        [StringLength(50)]
        public string TK3 { get; set; }

        [Column(Order = 2)]
        [StringLength(50)]
        public string SiteID { get; set; }

        [Column(Order = 3)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }
    }
}
