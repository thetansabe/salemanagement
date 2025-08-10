namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Reports_Info_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Reports_Info>
    {
        public void Configure(EntityTypeBuilder<E00T_Reports_Info> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Reports_Info_primary");
            builder.HasAlternateKey(o => new { o.ReportCode, o.PaperSize, o.IsPortrait });
        }
    }
}
