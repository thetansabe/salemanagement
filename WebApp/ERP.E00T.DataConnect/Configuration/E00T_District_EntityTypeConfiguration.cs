namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;

    internal partial class E00T_District_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_District>
    {
        public void Configure(EntityTypeBuilder<E00T_District> builder)
        {
            builder.Property(o => o.Id).HasColumnName("DistrictCode");
            long a = 1;
            builder.HasData(
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "1", DistrictCode = "1", DistrictName = "1", ProvinceCode = "provinceid1", DistrictNameE = "1", DistrictNameO = "1", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "2", DistrictCode = "2", DistrictName = "2", ProvinceCode = "provinceid2", DistrictNameE = "2", DistrictNameO = "2", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "3", DistrictCode = "3", DistrictName = "3", ProvinceCode = "provinceid3", DistrictNameE = "3", DistrictNameO = "3", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "4", DistrictCode = "4", DistrictName = "4", ProvinceCode = "provinceid4", DistrictNameE = "4", DistrictNameO = "4", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "5", DistrictCode = "5", DistrictName = "5", ProvinceCode = "provinceid5", DistrictNameE = "5", DistrictNameO = "5", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "6", DistrictCode = "6", DistrictName = "6", ProvinceCode = "provinceid6", DistrictNameE = "6", DistrictNameO = "6", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "7", DistrictCode = "7", DistrictName = "7", ProvinceCode = "provinceid7", DistrictNameE = "7", DistrictNameO = "7", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "8", DistrictCode = "8", DistrictName = "8", ProvinceCode = "provinceid8", DistrictNameE = "8", DistrictNameO = "8", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "9", DistrictCode = "9", DistrictName = "9", ProvinceCode = "provinceid1", DistrictNameE = "9", DistrictNameO = "9", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "10", DistrictCode = "10", DistrictName = "10", ProvinceCode = "provinceid2", DistrictNameE = "10", DistrictNameO = "10", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "11", DistrictCode = "11", DistrictName = "11", ProvinceCode = "provinceid3", DistrictNameE = "11", DistrictNameO = "11", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "12", DistrictCode = "12", DistrictName = "12", ProvinceCode = "provinceid4", DistrictNameE = "12", DistrictNameO = "12", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "13", DistrictCode = "13", DistrictName = "Binh Thanh", ProvinceCode = "provinceid5", DistrictNameE = "Binh Thanh", DistrictNameO = "Binh Thanh", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "14", DistrictCode = "14", DistrictName = "Binh Tan", ProvinceCode = "provinceid6", DistrictNameE = "Binh Tan", DistrictNameO = "Binh Tan", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "15", DistrictCode = "15", DistrictName = "Tan Binh", ProvinceCode = "provinceid7", DistrictNameE = "Tan Binh", DistrictNameO = "Tan Binh", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = Guid.NewGuid(), E00T_ProvinceId = "16", DistrictCode = "16", DistrictName = "Thu Duc", ProvinceCode = "provinceid8", DistrictNameE = "Thu Duc", DistrictNameO = "Thu Duc", CreatedBy = a, CreatedDate = DateTime.UtcNow }
                );
        }
    }
}
