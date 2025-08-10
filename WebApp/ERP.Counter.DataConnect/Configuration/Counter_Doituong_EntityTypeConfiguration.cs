using ERP.DataModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERP.Counter.DataConnect
{
    internal partial class Counter_Doituong_EntityTypeConfiguration : IEntityTypeConfiguration<Counter_Doituong>
    {
        public void Configure(EntityTypeBuilder<Counter_Doituong> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Counter_DoiTuong_primary");
            builder.HasAlternateKey(o => new { o.DoiTuong, o.TenForm });
        }
    }
}
