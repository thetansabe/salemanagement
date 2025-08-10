using ERP.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP.Base;

namespace ERP.Counter.Service
{
    public interface ICounterDoiTuongService : IService<Counter_Doituong>
    {
        IEnumerable<Counter_Doituong> LayDanhSachDoituong();
    }
}
