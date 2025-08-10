namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Voucher_Info_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Voucher_Info>
    {
        public void Configure(EntityTypeBuilder<E00T_Voucher_Info> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Voucher").HasMaxLength(50);
            builder.HasMany(e => e.E00T_Voucher_Item)
                .WithOne(e => e.E00T_Voucher_Info)
                .IsRequired()
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(e => e.E00T_VoucherType)
                .WithOne(e => e.E00T_Voucher_Info)
                .IsRequired()
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
