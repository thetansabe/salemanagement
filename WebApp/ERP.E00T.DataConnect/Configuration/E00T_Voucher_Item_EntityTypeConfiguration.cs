namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Voucher_Item_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Voucher_Item>
    {
        public void Configure(EntityTypeBuilder<E00T_Voucher_Item> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Voucher_Item_primary");
            builder.HasAlternateKey(o => new { o.Voucher, o.Key });
            builder.Property(o => o.E00T_Voucher_InfoId).IsRequired(false);
        }
    }
}
