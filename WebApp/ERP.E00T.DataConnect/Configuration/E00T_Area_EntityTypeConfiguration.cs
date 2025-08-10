namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    internal partial class E00T_Area_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Area>
    {
        public void Configure(EntityTypeBuilder<E00T_Area> builder)
        {
            builder.Property(o => o.Id).HasColumnName("AreaCode").HasMaxLength(50);
            short a = 1;
            builder.HasData(
                new { Id= "1", AreaName = "Mien Nam", AreaNameE = "South", AreaNameO = "South", CreatedBy = a, CreatedDate = DateTime.UtcNow });
        }
    }
}
