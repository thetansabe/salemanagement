
using ERP.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERP.DataModel
{
    [Table("Counter_", Schema ="Counter")]
    public partial class Counter_ : BaseDataModel<string>
    {
        //[Key]
        //[StringLength(50)]
        //public string MaCounter { get; set; }

        [Required]
        [StringLength(100)]
        public string TenCounter { get; set; }

        [Required]
        [StringLength(50)]
        public string KyHieu { get; set; }

        public int SoCuoi { get; set; }

        public byte ChieuDaiSo { get; set; }

        [StringLength(50)]
        public string DoiTuong { get; set; }

        public bool SuDung { get; set; }

        public bool Wait { get; set; }
    }
}
