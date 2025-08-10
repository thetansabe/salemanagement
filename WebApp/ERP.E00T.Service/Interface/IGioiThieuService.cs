using ERP.DataModel;
using ERP.Base;

namespace ERP.E00T.Service
{
    public interface IGioiThieuService : IService<E00T_GioiThieu>
    {
        E00T_GioiThieu GetOneItem(Guid id);
    }
}
