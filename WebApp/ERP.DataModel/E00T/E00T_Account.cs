namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Account", Schema = "E00T")]
    public partial class E00T_Account : BaseDataModel<Guid>
    {
        [StringLength(300)]
        public string AccName { get; set; }

        [StringLength(300)]
        public string AccNameE { get; set; }

        [StringLength(300)]
        public string AccNameO { get; set; }

        [StringLength(50)]
        public string AccType { get; set; }

        public int? Level { get; set; }

        public bool? HavePartner { get; set; }

        [StringLength(50)]
        public string PartnerType { get; set; }

        public bool? IsHeader { get; set; }

        [StringLength(50)]
        public string HeaderAcc { get; set; }

        public bool? IsDebAcc { get; set; }

        [StringLength(50)]
        public string CurrencyID { get; set; }

        [StringLength(50)]
        public string DBMethod { get; set; }

        [StringLength(50)]
        public string CRMethod { get; set; }

        //add this line to ensure this model when migration have CreateDate type timestamp(SqlServer) not timestamp without time zone(PostGres)
        [Timestamp]
        public override DateTime CreatedDate { get; set; }

        [Timestamp]
        public override DateTime? ModifiedDate { get; set; }
    }
}
