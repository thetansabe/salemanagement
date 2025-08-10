using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

namespace ERP.E00T.Repo
{
    public class ProductUnitRepository : Repository<E00T_ProductUnit>, IProductUnitRepository
    {
        public ProductUnitRepository() : base() { }
        public ProductUnitRepository(E00TContext iContext)
            : base(iContext)
        {
        }
                public E00T_ProductUnit AddWithProductId(Guid prodId, string unitName)
        {
            E00T_ProductUnit pUToAdd = new E00T_ProductUnit();
            pUToAdd.ProdId = prodId;
            pUToAdd.UnitName = unitName;
            pUToAdd.UnitID = 0;
            var result = this.DbSet.Add(pUToAdd);
            this.Context.SaveChanges();


            return result.Entity;

        }

        public IEnumerable<E00T_ProductUnit> GetUnitList(Guid productId)
        {
            var prodUnitQueryable = (from ul in this.DbSet
                              where ul.ProdId == productId
                              select ul);

            return prodUnitQueryable.ToList<E00T_ProductUnit>();
        }

        public E00T_ProductUnit Update(Guid productId, int pUnitId, string pUnitName)
        {
            var pUnitToUpdate = this.DbSet.Find(productId, pUnitId);
            pUnitToUpdate.UnitName = pUnitName;
            this.DbSet.Update(pUnitToUpdate);
            this.Context.SaveChanges();
            return pUnitToUpdate;

        }
    }
}
