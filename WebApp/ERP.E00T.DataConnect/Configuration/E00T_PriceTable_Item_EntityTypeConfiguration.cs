namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PriceTable_Item", Schema = "E00T")]

    internal class E00T_PriceTable_Item_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_PriceTable_Item>
    {
        public void Configure(EntityTypeBuilder<E00T_PriceTable_Item> builder)
        {
            builder.Property(o => o.Id).HasColumnName("PriceTable_Item_primary");
            //builder.HasAlternateKey(o => new { o.PriceID, o.ProdID, o.UnitID });
        }
    }
}
