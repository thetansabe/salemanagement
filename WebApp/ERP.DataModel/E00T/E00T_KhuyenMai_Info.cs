namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("KhuyenMai_Info", Schema = "E00T")]
    public partial class E00T_KhuyenMai_Info_Item : BaseDataModel<Guid>
    {
        [Key]
        [StringLength(50)]
        public string ID1 { get; set; }

        [StringLength(300)]
        public string Name { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public bool? Finish { get; set; }

        [StringLength(300)]
        public string Note { get; set; }
    }
}
