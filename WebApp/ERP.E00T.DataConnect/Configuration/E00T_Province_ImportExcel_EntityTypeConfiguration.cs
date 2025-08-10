namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Province_ImportExcel_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Province_ImportExcel>
    {
        public void Configure(EntityTypeBuilder<E00T_Province_ImportExcel> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Province_ImportExcel_primary").HasMaxLength(100);
            builder.HasAlternateKey(o => new { o.ProvinceCode, o.SiteID, o.UserID, o.STT });
        }
    }
}
