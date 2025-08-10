//namespace ERP.DataModel
//{
//    using ERP.DataModel;
//    using System;
//    using System.Collections.Generic;
//    using System.ComponentModel.DataAnnotations;
//    using System.ComponentModel.DataAnnotations.Schema;

//    [Table("MSG", Schema = "SYS")]

//    public partial class SYS_MSG : BaseDataModel<string>
//    {
//        [StringLength(200)]
//        public string MSG_V { get; set; }

//        [StringLength(200)]
//        public string MSG_E { get; set; }

//        [StringLength(200)]
//        public string MSG_O { get; set; }

//        [StringLength(50)]
//        public string CAP_ { get; set; }

//        public int? Handle_Level { get; set; }

//        [StringLength(200)]
//        public string NOTE { get; set; }

//        public int? INT1 { get; set; }

//        public int? INT2 { get; set; }

//        public int? INT3 { get; set; }

//        [StringLength(100)]
//        public string NV1 { get; set; }

//        [StringLength(100)]
//        public string NV2 { get; set; }

//        [StringLength(100)]
//        public string NV3 { get; set; }
//    }
//}
