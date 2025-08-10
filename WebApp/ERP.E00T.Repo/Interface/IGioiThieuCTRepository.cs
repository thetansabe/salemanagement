using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

namespace ERP.E00T.Repo
{
    public interface IGioiThieuCTRepository : IRepository<E00T_GioiThieu_CT>
    {
        E00T_GioiThieu_CT GetOneItem(Guid id);
        void Delete(Guid id);
    }
}
