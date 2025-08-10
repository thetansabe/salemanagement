
using ERP.DataModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERP.Counter.DataConnect
{
    internal partial class Counter_EntityTypeConfiguration : IEntityTypeConfiguration<Counter_>
    {
        public void Configure(EntityTypeBuilder<Counter_> builder)
        {
            builder.Property(o => o.Id).HasColumnName("MaCounter").HasMaxLength(50);
            builder.HasData(
                new Counter_() { Id = "PT", TenCounter = "Bang gia hang hoa", KyHieu = "PT-", SoCuoi = 0, ChieuDaiSo = 3, DoiTuong = "PT", SuDung = true, Wait = false }
            );
        }
    }
}
