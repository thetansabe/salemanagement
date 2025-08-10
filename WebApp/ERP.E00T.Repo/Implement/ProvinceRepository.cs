using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

namespace ERP.E00T.Repo
{
    public class ProvinceRepository : Repository<E00T_Province>, IProvinceRepository
    {
        public ProvinceRepository() : base() { }
        public ProvinceRepository(E00TContext iContext)
            : base(iContext)
        {
        }
    }
}
