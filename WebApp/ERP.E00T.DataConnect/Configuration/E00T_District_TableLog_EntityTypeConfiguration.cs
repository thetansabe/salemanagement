namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    internal partial class E00T_District_TableLog_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_District_TableLog>
    {
        public void Configure(EntityTypeBuilder<E00T_District_TableLog> builder)
        {
            builder.Property(o => o.Id).HasColumnName("District_TableLog_primary");
            builder.HasAlternateKey(o => new { o.DateLog, o.DistrictCode });
        }
    }
}
