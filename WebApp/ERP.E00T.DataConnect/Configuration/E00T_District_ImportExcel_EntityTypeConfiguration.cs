namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    internal class E00T_District_ImportExcel_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_District_ImportExcel>
    {
        public void Configure(EntityTypeBuilder<E00T_District_ImportExcel> builder)
        {
            builder.Property(o => o.Id).HasColumnName("District_ImportExcel_primary");
            builder.HasAlternateKey(o => new { o.DistrictCode, o.UserID, o.STT, o.SiteID });
        }
    }
}
