using ERP.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.E00T.Api
{
    public interface IGioiThieuCTController : IBasicController<E00T_GioiThieu_CT>
    {
        void Delete(Guid id);

        E00T_GioiThieu_CT GetOneItem(Guid id);
    }
}
