namespace ERP.Counter.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    internal partial class Counter__TableLog_EntityTypeConfiguration : IEntityTypeConfiguration<Counter__TableLog>
    {
        public void Configure(EntityTypeBuilder<Counter__TableLog> builder)
        {
            builder.Property(i => i.Id).HasColumnName("Counter_TableLog_primary");
            builder.HasAlternateKey(o => new { o.DateLog, o.MaCounter, o.TenCounter, o.KyHieu, o.SoCuoi, o.ChieuDaiSo, o.SuDung, o.Wait });
        }
    }
}
