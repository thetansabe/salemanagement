using ERP.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERP.DataModel
{
    [Table("Doituong", Schema = "Counter")]
    public partial class Counter_Doituong : BaseDataModel<long>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string DoiTuong { get; set; }

        [Column(Order = 1)]
        [StringLength(200)]
        public string TenForm { get; set; }
    }
}
