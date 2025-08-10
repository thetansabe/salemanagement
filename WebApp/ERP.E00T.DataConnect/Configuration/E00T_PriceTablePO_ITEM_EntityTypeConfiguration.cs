namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;


    internal class E00T_PriceTablePO_ITEM_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_PriceTablePO_ITEM>
    {
        public void Configure(EntityTypeBuilder<E00T_PriceTablePO_ITEM> builder)
        {
            builder.Property(o => o.Id).HasColumnName("PriceTablePO_ITEM_primary");
            builder.HasAlternateKey(o => new { o.PriceID, o.ProdID });
        }
    }
}
