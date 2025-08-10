namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Log_DoiTuong_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Log_DoiTuong>
    {
        public void Configure(EntityTypeBuilder<E00T_Log_DoiTuong> builder)
        {
            builder.Property(o => o.Id).HasColumnName("MaDTLog").HasMaxLength(100);
        }
    }
}
