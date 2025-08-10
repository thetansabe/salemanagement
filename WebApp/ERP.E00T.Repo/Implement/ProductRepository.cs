using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

namespace ERP.E00T.Repo
{
    public class ProductRepository : Repository<E00T_Product>, IProductRepository
    {
        public ProductRepository() : base() { }
        public ProductRepository(E00TContext iContext)
            : base(iContext)
        {
        }

        public E00T_Product Add(string productName, string productNameAlt, string prodId2)
        {
            E00T_Product product = new E00T_Product();
            product.ProdName = productName;
            product.Sign = productNameAlt;
            product.ProdID2 = prodId2;
            this.DbSet.Add(product);
            this.Context.SaveChanges(); 
            return product;
        }

        public IEnumerable<E00T_Product> GetAll()
        {
            var customProductLst = (from p in this.DbSet
                                   select p)
                                   .ToList();
            return customProductLst;
        }

        public E00T_Product Update(Guid productId, string productName)
        {
            var pToUpdate = this.DbSet.Find(productId);
            pToUpdate.ProdName = productName ?? "Default";
            this.DbSet.Update(pToUpdate);
            this.Context.SaveChanges();
            return pToUpdate;
        }
    }
}
