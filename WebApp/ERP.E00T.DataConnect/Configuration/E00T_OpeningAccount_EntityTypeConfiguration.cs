namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_OpeningAccount_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_OpeningAccount>
    {
        public void Configure(EntityTypeBuilder<E00T_OpeningAccount> builder)
        {
            builder.Property(o => o.Id).HasColumnName("OpeningAccount").HasMaxLength(100);
            builder.HasAlternateKey(o => new { o.AccCode, o.Year });
        }
    }
}
