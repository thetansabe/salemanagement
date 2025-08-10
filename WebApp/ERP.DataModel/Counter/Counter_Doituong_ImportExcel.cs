namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Doituong_ImportExcel", Schema = "Counter")]
    public partial class Counter_Doituong_ImportExcel : BaseDataModel<long>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string DoiTuong { get; set; }

        [Required]
        [StringLength(200)]
        public string TenForm { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string UserID { get; set; }

        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long STT { get; set; }
    }
}
