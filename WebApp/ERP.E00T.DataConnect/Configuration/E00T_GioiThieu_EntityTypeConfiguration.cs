namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    internal class E00T_GioiThieu_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_GioiThieu>
    {
        public void Configure(EntityTypeBuilder<E00T_GioiThieu> builder)
        {
            builder.Property(o => o.isUnique)
                .HasDefaultValue(1);
            builder.HasIndex(p => new { p.isUnique })
                .IsUnique();
            builder.Property(o => o.Id).HasColumnName("ID1");
        }
    }
}
