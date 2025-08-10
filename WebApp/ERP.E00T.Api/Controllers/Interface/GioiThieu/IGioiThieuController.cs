using ERP.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.E00T.Api
{
    public interface IGioiThieuController : IBasicController<E00T_GioiThieu>
    {
        E00T_GioiThieu GetOneItem(Guid id);
    }
}
