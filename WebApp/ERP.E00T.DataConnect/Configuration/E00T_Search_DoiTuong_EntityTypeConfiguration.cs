namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Search_DoiTuong", Schema = "E00T")]

    internal class E00T_Search_DoiTuong_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Search_DoiTuong>
    {
        public void Configure(EntityTypeBuilder<E00T_Search_DoiTuong> builder)
        {
            builder.Property(o => o.Id).HasColumnName("MaDTTK").HasMaxLength(50);
        }
    }
}
