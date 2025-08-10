using ERP.DataModel;
using ERP.E00T.Repo;
using ERP.Base;

namespace ERP.E00T.Service
{
    public interface IGioiThieuCTService : IService<E00T_GioiThieu_CT>
    {
        E00T_GioiThieu_CT GetOneItem(Guid id);

        void Delete(Guid id);
    }
}
