namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    internal class E00T_PriceTable_Item_TableLog_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_PriceTable_Item_TableLog>
    {
        public void Configure(EntityTypeBuilder<E00T_PriceTable_Item_TableLog> builder)
        {
            builder.Property(o => o.Id).HasColumnName("PriceTable_Item_TableLog_primary");
            builder.HasAlternateKey(o => new { o.DateLog, o.PriceID, o.ProdID, o.UnitID, o.CurrencyID });
        }
    }
}
