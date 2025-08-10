namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Reports_Item", Schema = "E00T")]

    public partial class E00T_Reports_Item : BaseDataModel<string>
    {
        [StringLength(50)]
        public string ImagesName { get; set; }

        //[Column(TypeName = "image")]
        //public byte[] Image { get; set; }

        [StringLength(300)]
        public string ImagePath { get; set; }
    }
}
