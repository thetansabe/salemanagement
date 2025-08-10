namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    internal class E00T_Account_ImportExcel_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Account_ImportExcel>
    {
        public void Configure(EntityTypeBuilder<E00T_Account_ImportExcel> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Account_Import_Excel_primary");
            builder.HasAlternateKey(o => new { o.AccCode, o.SiteID, o.UserID, o.STT });
        }
    }
}
