namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    internal partial class E00T_Account_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Account>
    {
        public void Configure(EntityTypeBuilder<E00T_Account> builder)
        {
            builder.Property(o => o.Id).HasColumnName("AccCode");
        }
    }
}
