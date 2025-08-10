namespace ERP.DataModel.MasterList
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("MasterList_", Schema = "MasterList")]

    public partial class MasterList_ : BaseDataModel<string>
    {
        public MasterList_()
        {
            MasterListData_ = new HashSet<MasterListData_>();
        }

        [Required]
        [StringLength(255)]
        public string ListName_V { get; set; }

        [Required]
        [StringLength(255)]
        public string ListName_E { get; set; }

        [Required]
        [StringLength(255)]
        public string ListName_O { get; set; }

        [Required]
        [StringLength(255)]
        public string Desc_ { get; set; }

        [Required]
        [StringLength(200)]
        public string ColName { get; set; }

        [Required]
        [StringLength(200)]
        public string FieldName { get; set; }

        [Required]
        [StringLength(200)]
        public string FieldWidth { get; set; }

        [Required]
        [StringLength(500)]
        public string FieldCaption_V { get; set; }

        [Required]
        [StringLength(500)]
        public string FieldCaption_E { get; set; }

        [Required]
        [StringLength(500)]
        public string FieldCaption_O { get; set; }

        public bool Dis_Con { get; set; }

        public int RO { get; set; }

        public virtual ICollection<MasterListData_> MasterListData_ { get; set; }
    }
}
