using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

namespace ERP.E00T.Repo
{
    public interface IProductRepository: IRepository<E00T_Product>
    {
        IEnumerable<E00T_Product> GetAll();
        E00T_Product Add(string productName, string productNameAlt, string prodId2);
        E00T_Product Update(Guid productId, string productName);





    }
}
