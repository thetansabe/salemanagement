//namespace ERP.DataModel
//{
//    using ERP.DataModel;
//    using System;
//    using System.Collections.Generic;
//    using System.ComponentModel.DataAnnotations;
//    using System.ComponentModel.DataAnnotations.Schema;

//    [Table("Info_TableLog", Schema = "SYS")]

//    public partial class Sys_Info_TableLog : BaseDataModel<Guid>
//    {
//        [Column(Order = 0)]
//        public DateTime DateLog { get; set; }

//        [StringLength(50)]
//        public string ActionLog { get; set; }

//        [StringLength(50)]
//        public string UserLog { get; set; }

//        [StringLength(50)]
//        public string HostLog { get; set; }

//        [Column(Order = 1)]
//        [StringLength(50)]
//        public string Key { get; set; }

//        [StringLength(500)]
//        public string Value { get; set; }

//        [StringLength(500)]
//        public string Note { get; set; }

//        [StringLength(100)]
//        public string Group { get; set; }

//        public int? RO { get; set; }
//    }
//}
