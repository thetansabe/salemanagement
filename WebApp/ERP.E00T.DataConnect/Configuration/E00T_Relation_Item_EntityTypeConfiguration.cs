namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Relation_Item_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Relation_Item>
    {
        public void Configure(EntityTypeBuilder<E00T_Relation_Item> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Relation_Item_primary").HasMaxLength(100);
            builder.HasAlternateKey(o => new { o.LeftRelation, o.RightRelation, o.Relation });
        }
    }
}
