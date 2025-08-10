namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("KhuyenMai_Item_TableLog", Schema = "E00T")]

    internal class E00T_KhuyenMai_Item_TableLog_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_KhuyenMai_Item_TableLog>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<E00T_KhuyenMai_Item_TableLog> builder)
        {
            builder.Property(o => o.Id).HasColumnName("KhuyenMai_Item_TableLog_primary");
            builder.HasAlternateKey(o => new { o.DateLog, o.ID1 });
        }
    }
}
