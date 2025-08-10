using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

namespace ERP.E00T.Repo
{
    public interface IProductUnitRepository: IRepository<E00T_ProductUnit>
    {
        IEnumerable<E00T_ProductUnit> GetUnitList(Guid productId);

        E00T_ProductUnit AddWithProductId(Guid ProdId, string unitName);

        E00T_ProductUnit Update(Guid productId, int pUnitId, string pUnitName);
    }
}
