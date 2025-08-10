namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_VIPCARD_ImportExcel_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_VIPCARD_ImportExcel>
    {
        public void Configure(EntityTypeBuilder<E00T_VIPCARD_ImportExcel> builder)
        {
            builder.Property(o => o.Id).HasColumnName("VIPCARD_ImportExcel_primary").HasMaxLength(100);
            builder.HasAlternateKey(o => new { o.CardID, o.SiteID, o.UserID, o.STT });
        }
    }
}
