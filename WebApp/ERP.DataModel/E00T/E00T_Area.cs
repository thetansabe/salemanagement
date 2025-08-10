namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Area", Schema = "E00T")]
    public partial class E00T_Area : BaseDataModel<string>
    {
        public E00T_Area()
        {
            E00T_Province = new HashSet<E00T_Province>();
        }

        [StringLength(300)]
        public string AreaName { get; set; }

        [StringLength(300)]
        public string AreaNameE { get; set; }

        [StringLength(300)]
        public string AreaNameO { get; set; }

        public virtual ICollection<E00T_Province> E00T_Province { get; set; }
    }
}
