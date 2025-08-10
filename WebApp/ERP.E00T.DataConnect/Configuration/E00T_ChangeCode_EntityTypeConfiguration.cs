namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    internal partial class E00T_ChangeCode_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_ChangeCode>
    {
        public void Configure(EntityTypeBuilder<E00T_ChangeCode> builder)
        {
            builder.Property(o => o.Id).HasColumnName("ChangeCode_primary").HasMaxLength(100);
            builder.HasAlternateKey(o => new { o.TableCode, o.ColCode, o.Group });
        }
    }
}
