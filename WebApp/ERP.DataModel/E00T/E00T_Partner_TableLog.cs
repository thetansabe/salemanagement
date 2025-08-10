namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Partner_TableLog", Schema = "E00T")]

    public partial class E00T_Partner_TableLog : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        public DateTime DateLog { get; set; }

        [StringLength(50)]
        public string ActionLog { get; set; }

        [StringLength(50)]
        public string UserLog { get; set; }

        [StringLength(50)]
        public string HostLog { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string PartnerCode { get; set; }

        [StringLength(50)]
        public string PartnerCode2 { get; set; }

        [Column(Order = 2)]
        [StringLength(300)]
        public string PartnerName { get; set; }

        [StringLength(300)]
        public string PartnerNameE { get; set; }

        [StringLength(300)]
        public string PartnerNameO { get; set; }

        [StringLength(300)]
        public string RepresenPerson { get; set; }

        [StringLength(300)]
        public string ContactInfo { get; set; }

        [StringLength(50)]
        public string PartnerCat { get; set; }

        public DateTime? Brithday { get; set; }

        public DateTime? DateWorks { get; set; }

        [StringLength(50)]
        public string DepartID { get; set; }

        [StringLength(50)]
        public string PostTitle { get; set; }

        [StringLength(50)]
        public string Company { get; set; }

        [StringLength(50)]
        public string AccDebt { get; set; }

        [StringLength(300)]
        public string Address { get; set; }

        [StringLength(50)]
        public string District { get; set; }

        [StringLength(300)]
        public string Nation { get; set; }

        [StringLength(50)]
        public string Tel { get; set; }

        [StringLength(50)]
        public string Fax { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [StringLength(50)]
        public string TaxCode { get; set; }

        [StringLength(50)]
        public string BankAccNo { get; set; }

        [StringLength(300)]
        public string BankName { get; set; }

        [StringLength(50)]
        public string ClassID { get; set; }

        [Column(Order = 3)]
        [StringLength(50)]
        public string PartnerType { get; set; }

        public double? DayLimit { get; set; }

        public double? AmountLimit { get; set; }

        public double? ItemLimit { get; set; }

        public double? AmountOverdue { get; set; }

        public double? ItemOverdue { get; set; }

        public int? Applied { get; set; }

        [StringLength(50)]
        public string Sup_AccDebt { get; set; }

        public double? SalesDiscount { get; set; }

        [StringLength(50)]
        public string PartnerKind { get; set; }
    }
}
