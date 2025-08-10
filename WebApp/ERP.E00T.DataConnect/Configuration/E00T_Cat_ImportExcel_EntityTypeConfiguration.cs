namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal partial class E00T_Cat_ImportExcel_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Cat_ImportExcel>
    {
        public void Configure(EntityTypeBuilder<E00T_Cat_ImportExcel> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Cat_ImportExcel_primary");
            builder.HasAlternateKey(o => new { o.Code, o.Type, o.SiteID, o.UserID, o.STT });
        }
    }
}
