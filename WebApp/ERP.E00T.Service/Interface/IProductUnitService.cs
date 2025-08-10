using ERP.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.E00T.Service
{
    public interface IProductUnitService
    {
        IEnumerable<E00T_ProductUnit> GetUnitList(Guid productId);

        void AddWithProductId(Guid prodId, string unitName);
    }
}
