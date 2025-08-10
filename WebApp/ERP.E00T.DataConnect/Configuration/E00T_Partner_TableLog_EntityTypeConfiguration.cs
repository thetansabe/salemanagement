namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Partner_TableLog_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Partner_TableLog>
    {
        public void Configure(EntityTypeBuilder<E00T_Partner_TableLog> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Partner_TableLog_primary");
            builder.HasAlternateKey(o => new { o.DateLog, o.PartnerCode, o.PartnerName, o.PartnerType });
        }
    }
}
