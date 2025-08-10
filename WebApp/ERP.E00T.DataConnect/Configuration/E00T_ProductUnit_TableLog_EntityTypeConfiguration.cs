namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_ProductUnit_TableLog_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_ProductUnit_TableLog>
    {
        public void Configure(EntityTypeBuilder<E00T_ProductUnit_TableLog> builder)
        {
            builder.Property(o => o.Id).HasColumnName("ProductUnit_TableLog_primary");
            builder.HasKey(o => new { o.DateLog, o.ProdID, o.UnitID });
        }
    }
}
