namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_RATE_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_RATE>
    {
        public void Configure(EntityTypeBuilder<E00T_RATE> builder)
        {
            builder.Property(o => o.Id).HasColumnName("RATE_primary");
            builder.HasKey(o => new { o.CurrencyID, o.DateCreate });
        }
    }
}
