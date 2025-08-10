using ERP.DataModel;
using ERP.E00T.Service;
using Microsoft.AspNetCore.Mvc;

namespace ERP.E00T.Api.Controllers
{
    public interface IProductController
    {
        ProductWUnit Add(string productName, string unitName);

        IEnumerable<ProductWUnit> GetAllCustom();

        ProductWUnit GetOneCustom(Guid productId, int unitId);

        ProductWUnit UpdateCustom(ProductWUnit pToUpdate);

        void DeleteCustom(Guid productId);
    }
}
