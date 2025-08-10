using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERP.DataModel
{

    [Table("HDBH_DATA", Schema = "E05T")]

    public partial class E05T_HDBH_DATA : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string ID1 { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string PaymentType { get; set; }

        public double? Amount { get; set; }

        public double? ExchangeRate { get; set; }

        public double? TotalAmount { get; set; }
    }
}
