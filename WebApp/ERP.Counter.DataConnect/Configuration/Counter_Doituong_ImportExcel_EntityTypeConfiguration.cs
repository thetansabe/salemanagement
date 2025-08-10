namespace ERP.Counter.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    internal partial class Counter_Doituong_ImportExcel_EntityTypeConfiguration : IEntityTypeConfiguration<Counter_Doituong_ImportExcel>
    {
        public void Configure(EntityTypeBuilder<Counter_Doituong_ImportExcel> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Counter_Doituong_ImportExcel_primary");
            builder.HasAlternateKey(o => new { o.DoiTuong, o.UserID, o.STT });
        }
    }
}
