namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Province_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Province>
    {
        public void Configure(EntityTypeBuilder<E00T_Province> builder)
        {
            builder.Property(o => o.Id).HasColumnName("ProvinceCode").HasMaxLength(50);
            short a = 1;
            builder.HasData(
                new { Id = "provinceid1", E00T_AreaId = "1", ProvinceName = "Ho Chi Minh", AreaCode = "1", ProvinceNameE = "Ho Chi Minh", ProvinceNameO = "Ho Chi Minh", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = "provinceid2", E00T_AreaId = "1", ProvinceName = "Ha Noi", AreaCode = "1", ProvinceNameE = "Ha Noi", ProvinceNameO = "Ha Noi", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = "provinceid4", E00T_AreaId = "1", ProvinceName = "Hai Phong", AreaCode = "1", ProvinceNameE = "Hai Phong", ProvinceNameO = "Hai Phong", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = "provinceid5", E00T_AreaId = "1", ProvinceName = "Long An", AreaCode = "1", ProvinceNameE = "Long An", ProvinceNameO = "Long An", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = "provinceid6", E00T_AreaId = "1", ProvinceName = "Buon Me Thuot", AreaCode = "1", ProvinceNameE = "Buon Me Thuot", ProvinceNameO = "Buon Me Thuot", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = "provinceid7", E00T_AreaId = "1", ProvinceName = "Quang Ninh", AreaCode = "1", ProvinceNameE = "Quang Ninh", ProvinceNameO = "Quang Ninh", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = "provinceid8", E00T_AreaId = "1", ProvinceName = "Quang Nam", AreaCode = "1", ProvinceNameE = "Quang Nam", ProvinceNameO = "Quang Nam", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = "provinceid9", E00T_AreaId = "1", ProvinceName = "Hue", AreaCode = "1", ProvinceNameE = "Hue", ProvinceNameO = "Hue", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = "provinceid3", E00T_AreaId = "1", ProvinceName = "Nha Trang", AreaCode = "1", ProvinceNameE = "Nha Trang", ProvinceNameO = "Nha Trang", CreatedBy = a, CreatedDate = DateTime.UtcNow },
                new { Id = "provinceid10",E00T_AreaId = "1",ProvinceName = "Quang Binh", AreaCode = "1", ProvinceNameE = "Quang Binh", ProvinceNameO = "Quang Binh", CreatedBy = a, CreatedDate = DateTime.UtcNow });
        }
    }
}
