//namespace ERP.DataModel
//{
//    using ERP.DataModel;
//    using System;
//    using System.Collections.Generic;
//    using System.ComponentModel.DataAnnotations;
//    using System.ComponentModel.DataAnnotations.Schema;

//    [Table("ERR", Schema = "SYS")]

//    public partial class SYS_ERR : BaseDataModel<Guid>
//    {
//        [StringLength(200)]
//        public string APP_MSG { get; set; }

//        [StringLength(500)]
//        public string SYS_MSG { get; set; }

//        [StringLength(100)]
//        public string HOST_ID { get; set; }

//        public DateTime? TIME_ { get; set; }

//        public int? ERROR_LEVEL { get; set; }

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
