namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    internal class E00T_Product_BarCode_ImportExcel_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Product_BarCode_ImportExcel>
    {
        public void Configure(EntityTypeBuilder<E00T_Product_BarCode_ImportExcel> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Product_BarCode_ImportExcel_primary");
            builder.HasAlternateKey(o => new { o.SiteID, o.ProdID, o.BarCode, o.UserID, o.STT });
        }
    }
}
