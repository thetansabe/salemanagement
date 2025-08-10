namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("TableLog", Schema = "Counter")]
    public partial class Counter__TableLog : BaseDataModel<long>
    {
        [Column(Order = 0)]
        public DateTime DateLog { get; set; }

        [StringLength(50)]
        public string ActionLog { get; set; }

        [StringLength(50)]
        public string UserLog { get; set; }

        [StringLength(50)]
        public string HostLog { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string MaCounter { get; set; }

        [Column(Order = 2)]
        [StringLength(100)]
        public string TenCounter { get; set; }

        [Column(Order = 3)]
        [StringLength(50)]
        public string KyHieu { get; set; }

        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SoCuoi { get; set; }

        [Column(Order = 5)]
        public byte ChieuDaiSo { get; set; }

        [StringLength(50)]
        public string DoiTuong { get; set; }

        [Column(Order = 6)]
        public bool SuDung { get; set; }

        [Column(Order = 7)]
        public bool Wait { get; set; }
    }
}
