namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Search_KieuDL_DLloc_Ten_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Search_KieuDL_DLloc_Ten>
    {
        public void Configure(EntityTypeBuilder<E00T_Search_KieuDL_DLloc_Ten> builder)
        {
            builder.Property(o => o.Id).HasColumnName("DKLoc").HasMaxLength(50);
        }
    }
}
