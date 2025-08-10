namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Product_Barcode_Unit_ImportExcel_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Product_Barcode_Unit_ImportExcel>
    {
        public void Configure(EntityTypeBuilder<E00T_Product_Barcode_Unit_ImportExcel> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Product_Barcode_Unit_ImportExcel_primary");
            builder.Property(e => e.ProdClass)
                .HasPrecision(20, 0);
            builder.HasAlternateKey(o => new { o.ProdID, o.SiteID, o.UnitID, o.BarCode, o.UserID, o.STT });
        }
    }
}
