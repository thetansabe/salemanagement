using ERP.DataModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.E00T.DataConnect
{

    internal partial class E00T_Bank_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_Bank>
    {
        public void Configure(EntityTypeBuilder<E00T_Bank> builder)
        {
            builder.Property(o => o.Id).HasColumnName("BankID").HasMaxLength(50);
        }
    }
}
