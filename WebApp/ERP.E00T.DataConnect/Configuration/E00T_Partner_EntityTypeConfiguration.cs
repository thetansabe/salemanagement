namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    internal class E00T_Partner_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Partner>
    {
        public void Configure(EntityTypeBuilder<E00T_Partner> builder)
        {
            builder.Property(o => o.Id).HasColumnName("PartnerCode1");
            builder.Property(o => o.RepresenPerson).IsRequired(false);
            builder.Property(o => o.Brithday).IsRequired(false);
            builder.Property(o => o.DateWorks).IsRequired(false);
            builder.Property(o => o.ContactInfo).IsRequired(false);
            builder.Property(o => o.PostTitle).IsRequired(false);
            builder.Property(o => o.Company).IsRequired(false);
            builder.Property(o => o.AccDebt).IsRequired(false);
            builder.Property(o => o.District).IsRequired(false);
            builder.Property(o => o.Nation).IsRequired(false);
            builder.Property(o => o.Tel).IsRequired(false);
            builder.Property(o => o.Fax).IsRequired(false);
            builder.Property(o => o.Email).IsRequired(false);
            builder.Property(o => o.TaxCode).IsRequired(false);
            builder.Property(o => o.BankAccNo).IsRequired(false);
            builder.Property(o => o.BankName).IsRequired(false);
            builder.Property(o => o.ClassID).IsRequired(false);
            builder.Property(o => o.Sup_AccDebt).IsRequired(false);
            builder.Property(o => o.PartnerKind).IsRequired(false);


            builder.Property(o => o.PartnerCode2).IsRequired(true).HasComputedColumnSql("[PartnerCode1]");
            builder.Property(o => o.PartnerNameE).IsRequired(true).HasComputedColumnSql("[PartnerName]");
            builder.Property(o => o.PartnerNameO).IsRequired(true).HasComputedColumnSql("[PartnerName]");

            builder.Property(o => o.DayLimit).IsRequired(true).HasDefaultValue(0D);
            builder.Property(o => o.AmountLimit).IsRequired(true).HasDefaultValue(0D);
            builder.Property(o => o.ItemLimit).IsRequired(true).HasDefaultValue(0D);
            builder.Property(o => o.AmountOverdue).IsRequired(true).HasDefaultValue(0D);
            builder.Property(o => o.ItemOverdue).IsRequired(true).HasDefaultValue(0D);
            builder.Property(o => o.SalesDiscount).IsRequired(true).HasDefaultValue(0D);
            builder.Property(o => o.Applied).IsRequired(true).HasDefaultValue(-1);

            builder.Property(o => o.CreatedBy).IsRequired(true).HasDefaultValue(1);
            builder.Property(o => o.CreatedDate).IsRequired(true).HasDefaultValueSql("getdate()");

            builder.HasData(
                new { Id = new Guid(), PartnerCode = "ID000", PartnerName = "Cty iNet Solutions", PartnerCat="ID000", DepartID = "ID000", Address= "115/100 Lê Văn Sỹ, Phường 13, Phú Nhuận, TP.HCM", Nation= "Việt Nam", Tel= "08. 3991 9148 - 3991 9150",PartnerType= "KH|NCC|NV|"  },
                new { Id = new Guid(), PartnerCode = "KVL", PartnerName = "Khách hàng vãng lai", PartnerCat="ID000", DepartID = "KVL", Address= "Khách hàng vãng lai", Nation= "Việt Nam",PartnerType= "KH|NCC|NV|"}
            );
        }
    }
}
