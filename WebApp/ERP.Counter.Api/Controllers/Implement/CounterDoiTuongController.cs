using ERP.DataModel;
using ERP.Counter.Service;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP.Base;

namespace ERP.Counter.Api
{
    [ApiController]
    [Route("CounterDoiTuong")]
    public class CounterDoiTuongController : BasicController<Counter_Doituong>, ICounterDoiTuongController
    {
        public CounterDoiTuongController(IService<Counter_Doituong> iService)
            : base(iService)
        {

        }

        //A_LayDanhSachDoiTuong (in Common.vb) == GetAll (in BasicController.cs)
    }
}
