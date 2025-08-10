namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    internal partial class E00T_Cat_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Cat>
    {
        public void Configure(EntityTypeBuilder<E00T_Cat> builder)
        {
            builder.Property(o => o.Id).HasColumnName("Cat_primary");
            builder.HasAlternateKey(o => new { o.Code, o.Type });

            builder.Property(c => c.Note).IsRequired(false);
            builder.Property(c => c.TK1).IsRequired(false);
            builder.Property(c => c.TK2).IsRequired(false);
            builder.Property(c => c.TK3).IsRequired(false);
            builder.Property(o => o.CreatedDate).IsRequired(true).HasDefaultValueSql("getdate()");
            builder.Property(o => o.CreatedBy).IsRequired(true).HasDefaultValue(1);

            builder.HasData(
                new { Id = new Guid("0cf0ec7b-7dad-4749-bab3-40a9072ca55a"), Code = "F01", Name = "Vụ Việc", Type = "Affair" },
                new { Id = new Guid("10d72878-0794-48c3-a7fe-a6ddc05a4faa"), Code = "ID000", Name = "Nhóm đối tượng mặc định", Type="Part" },
                new { Id = new Guid("1710e3e8-b2ec-4f17-b570-2f62224d058b"), Code = "ID000", Name = "Nhóm hàng hóa mặc định", Type="Prod" }
            );
        }
    }
}
