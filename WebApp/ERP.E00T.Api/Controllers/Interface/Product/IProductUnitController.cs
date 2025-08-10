using ERP.DataModel;

namespace ERP.E00T.Api.Controllers.Interface.Product
{
    public interface IProductUnitController
    {
        IEnumerable<E00T_ProductUnit> GetUnitList(Guid productId);
        void AddWithProductId(Guid prodId, string unitName);
    }
}
