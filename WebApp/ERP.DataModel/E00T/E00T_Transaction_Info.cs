namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Transaction_Info", Schema = "E00T")]

    public partial class E00T_Transaction_Info : BaseDataModel<string>
    {
        [StringLength(50)]
        public string TenGD { get; set; }

        [StringLength(50)]
        public string KhachHang { get; set; }

        [StringLength(50)]
        public string LoaiGD { get; set; }

        [StringLength(50)]
        public string NguoiLienHe { get; set; }

        public DateTime? NgayGD { get; set; }

        [StringLength(50)]
        public string ThoiGianTH { get; set; }

        [StringLength(50)]
        public string NguoiTH { get; set; }

        [StringLength(50)]
        public string NoiDung { get; set; }
    }
}
