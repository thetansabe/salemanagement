using ERP.Base;
using ERP.DataModel;
using ERP.E00T.Repo;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.E00T.Service
{
    public class ProductUnitService : Service<E00T_ProductUnit>, IProductUnitService
    {
        IProductUnitRepository _productUnitRepository;

        public ProductUnitService(IUnitOfWork<E00T_ProductUnit> iUoW) : base(iUoW) 
        {
            if (iUoW.EntityRepository<ProductUnitRepository>() is IRepository<E00T_ProductUnit> productUnitRepo)
            {
                _productUnitRepository = productUnitRepo as IProductUnitRepository;
            }
        }

        public void AddWithProductId(Guid prodId, string unitName)
        {
            _productUnitRepository.AddWithProductId(prodId, unitName); 
        }

        public IEnumerable<E00T_ProductUnit> GetUnitList(Guid productId)
        {
            return _productUnitRepository.GetUnitList(productId);
        }
    }
}
