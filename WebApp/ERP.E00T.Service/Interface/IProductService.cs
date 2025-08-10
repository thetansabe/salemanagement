using ERP.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.E00T.Service
{
    public interface IProductService
    {
        ProductWUnit Add(string productName, string unitName);

        IEnumerable<ProductWUnit> GetAllCustom();

        ProductWUnit Get(Guid productId, int unitId);

        ProductWUnit UpdateCustom(ProductWUnit pToUpdate);

        bool DeleteCustom(Guid productId);
    }
}
