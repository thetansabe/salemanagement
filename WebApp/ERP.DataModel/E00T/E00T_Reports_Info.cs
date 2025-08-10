namespace ERP.DataModel
{
    using ERP.DataModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Reports_Info", Schema = "E00T")]

    public partial class E00T_Reports_Info : BaseDataModel<Guid>
    {
        [Column(Order = 0)]
        [StringLength(50)]
        public string ReportCode { get; set; }

        [StringLength(300)]
        public string ReportName { get; set; }

        [Column(Order = 1)]
        [StringLength(50)]
        public string PaperSize { get; set; }

        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IsPortrait { get; set; }

        [StringLength(50)]
        public string ImagesCode { get; set; }
    }
}
