//namespace ERP.DataModel
//{
//    using ERP.DataModel;
//    using System;
//    using System.Collections.Generic;
//    using System.ComponentModel.DataAnnotations;
//    using System.ComponentModel.DataAnnotations.Schema;

//    [Table("Exists", Schema = "SYS")]

//    public partial class Sys_Exists : BaseDataModel<Guid>
//    {
//        [Column(Order = 0)]
//        [StringLength(50)]
//        public string ObjID { get; set; }

//        [StringLength(200)]
//        public string ObjName { get; set; }

//        [Column(Order = 1)]
//        [DatabaseGenerated(DatabaseGeneratedOption.None)]
//        public int IDTonTai { get; set; }

//        [StringLength(200)]
//        public string NameTonTai { get; set; }

//        [StringLength(200)]
//        public string Note { get; set; }
//    }
//}
