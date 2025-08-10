//namespace ERP.DataModel
//{
//    using ERP.DataModel;
//    using System;
//    using System.Collections.Generic;
//    using System.ComponentModel.DataAnnotations;
//    using System.ComponentModel.DataAnnotations.Schema;

//    [Table("QRY", Schema = "SYS")]

//    public partial class Sys_QRY : BaseDataModel<Guid>
//    {
//        [Column(Order = 0)]
//        [StringLength(50)]
//        public string QryID { get; set; }

//        [Column(Order = 1)]
//        [StringLength(100)]
//        public string objNam { get; set; }

//        [Column(Order = 2)]
//        [StringLength(4000)]
//        public string QryStr { get; set; }

//        [StringLength(100)]
//        public string Desc_ { get; set; }
//    }
//}
