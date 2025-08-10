namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Province", Schema = "E00T")]

    public partial class E00T_Province : BaseDataModel<string>
    {
        public E00T_Province()
        {
            E00T_District = new HashSet<E00T_District>();
        }

        [StringLength(300)]
        public string ProvinceName { get; set; }

        [StringLength(300)]
        public string ProvinceNameE { get; set; }

        [StringLength(300)]
        public string ProvinceNameO { get; set; }

        // Foreign key
        [StringLength(50)]
        public string AreaCode { get; set; }
        [ForeignKey(nameof(AreaCode))]

        public virtual E00T_Area E00T_Area { get; set; }

        public virtual ICollection<E00T_District> E00T_District { get; set; }
    }
}
