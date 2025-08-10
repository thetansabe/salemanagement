using ERP.DataModel;
using ERP.E00T.Repo;
using ERP.Base;

namespace ERP.E00T.Service
{
    public class ProvinceService: Service<E00T_Province>, IProvinceService
    {
        public ProvinceService(UnitOfWork<E00T_Province> iUoW)
            : base(iUoW)
        {
        }
    }
}
