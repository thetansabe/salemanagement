namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Product_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Product>
    {
        public void Configure(EntityTypeBuilder<E00T_Product> builder)
        {
            builder.Property(o => o.Id).HasColumnName("ProdID").HasDefaultValueSql("newid()");
            builder.Property(o => o.ProdNameE).IsRequired(true).HasComputedColumnSql("[ProdName]");
            builder.Property(o => o.ProdNameO).IsRequired(true).HasComputedColumnSql("[ProdName]");
            builder.Property(o => o.Sign).IsRequired(false);
            builder.Property(o => o.Size).IsRequired(false);
            builder.Property(o => o.Color).IsRequired(false);
            builder.Property(o => o.Weight).IsRequired(false);
            builder.Property(o => o.Dimension).IsRequired(false);
            builder.Property(o => o.Position).IsRequired(false);
            builder.Property(o => o.Packing).IsRequired(false);
            builder.Property(o => o.ImagePath).IsRequired(false);

            builder.Property(o => o.ProdCat).IsRequired(true).HasDefaultValue("ID000");
            builder.Property(o => o.ProdClass).IsRequired(true).HasDefaultValue("HH");
            builder.Property(o => o.SupplierID).IsRequired(false).HasDefaultValue("ID000");

            builder.Property(o => o.GL_Ledger_Asset).IsRequired(false);
            builder.Property(o => o.GL_COGS).IsRequired(false);
            builder.Property(o => o.GL_GROSS).IsRequired(false);
            builder.Property(o => o.COGS_Method).IsRequired(false);
            builder.Property(o => o.StockReport).IsRequired(false);
            builder.Property(o => o.ProdID2).IsRequired(false);
            builder.Property(o => o.UnitIDInfo).IsRequired(false);
            builder.Property(o => o.DateCreate).IsRequired(true).HasDefaultValueSql("getdate()");
            builder.Property(o => o.DateExpiration).IsRequired(false);
            builder.Property(o => o.Note).IsRequired(false);
            builder.Property(o => o.Reorder_level).IsRequired(false);
            builder.Property(o => o.CreatedDate).IsRequired(true).HasDefaultValueSql("getdate()");
            builder.Property(o => o.CreatedBy).IsRequired(true).HasDefaultValue(1);
            builder.Property(o => o.Id).HasColumnName("ProdID");

        }
    }
}
