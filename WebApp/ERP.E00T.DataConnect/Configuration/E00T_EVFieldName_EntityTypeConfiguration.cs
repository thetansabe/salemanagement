namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    internal class E00T_EVFieldName_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_EVFieldName>
    {
        public void Configure(EntityTypeBuilder<E00T_EVFieldName> builder)
        {
            builder.Property(o => o.Id).HasColumnName("EVFieldName_primary").HasMaxLength(50);
            builder.HasKey(o => new { o.Tablename, o.FieldName });
        }
    }
}
