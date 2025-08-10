namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Province_TableLog_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Province_TableLog>
    {
        public void Configure(EntityTypeBuilder<E00T_Province_TableLog> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Province_TableLog_primary").HasMaxLength(100);
            builder.HasAlternateKey(o => new { o.DateLog, o.ProvinceCode });
        }
    }
}
