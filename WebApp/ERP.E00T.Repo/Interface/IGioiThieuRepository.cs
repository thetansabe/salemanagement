using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

namespace ERP.E00T.Repo
{
    public interface IGioiThieuRepository: IRepository<E00T_GioiThieu>, IDisposable
    {
        E00T_GioiThieu GetOneItem(Guid id);

    }
}
