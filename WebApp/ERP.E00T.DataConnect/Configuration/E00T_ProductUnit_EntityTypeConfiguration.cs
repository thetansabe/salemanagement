namespace ERP.E00T.DataConnect
{
    using ERP.DataModel;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;


    internal class E00T_ProductUnit_EntityTypeConfiguration : IEntityTypeConfiguration<E00T_ProductUnit>
    {
        public void Configure(EntityTypeBuilder<E00T_ProductUnit> builder)
        {
            builder.Ignore(o => o.Id);

            builder.Property(o => o.ProdId)
                   .HasColumnName("ProdId")
                   .HasColumnOrder(0);
            

            
            builder.HasOne(o => o.E00T_Product)
                   .WithMany(p => p.E00T_ProductUnit)
                   .HasForeignKey("ProdId")
                   .OnDelete(DeleteBehavior.Cascade);


            builder.HasKey(o => new { o.ProdId, o.UnitID });
            builder.Property(o => o.UnitID).IsRequired(true).ValueGeneratedOnAdd();
            builder.Property(o => o.CreatedBy).IsRequired(true).HasDefaultValue(1);
            builder.Property(o => o.CreatedDate).IsRequired(true).HasDefaultValueSql("getdate()");
            builder.Property(o => o.UnitNameE).IsRequired(true).HasComputedColumnSql("[UnitName]");
            builder.Property(o => o.UnitNameO).IsRequired(true).HasComputedColumnSql("[UnitName]");


        }
    }
}
