namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Product_ImportExcel_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Product_ImportExcel>
    {
        public void Configure(EntityTypeBuilder<E00T_Product_ImportExcel> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Product_ImportExcel_primary");
            builder.HasKey(o => new { o.UserID, o.STT });
        }
    }
}
