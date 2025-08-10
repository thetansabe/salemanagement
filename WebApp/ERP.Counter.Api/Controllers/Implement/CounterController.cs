using ERP.DataModel;
using ERP.Counter.Service;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP.Base;
using ERP.Counter.Helper;

namespace ERP.Counter.Api
{
    [ApiController]
    [Route("Counter")]
    public class CounterController : BasicController<Counter_>, ICounterController
    {
        private CounterService counterService;

        public CounterController(IService<Counter_> iService)
            : base(iService)
        {
            counterService = (CounterService)currentService;
        }

        //A_LayDanhSachCongTo (in Common.vb) == GetAll (already exists in BasicController.cs)

        //A_LayCongto(where tenForm) (in Common.vb) == GetCounterWithDoiTuong where tenForm
        [HttpGet("LayCongtoBangTenFormDoiTuong")]
        public IEnumerable<Counter_> GetCounterWithDoiTuong([FromQuery] string tenForm)
        {
            return counterService.GetCounterWithDoiTuong(tenForm);
        }

        //A_GhiTangSoCuoi(ByVal maCongTo As String)
        [HttpGet("GhiTangSoCuoi")]
        public StatusResponse GhiTangSoCuoi([FromQuery] string maCounter)
        {
            return counterService.GhiTangSoCuoi(maCounter);
        }

        //A_TraCo(ByVal maCongTo As String)
        [HttpGet("TraCo")]
        public StatusResponse TraCo([FromQuery] string maCounter)
        {
            return counterService.TraCo(maCounter);
        }

        //A_GetNextCode(ByVal maCongTo As String)
        [HttpGet("GetNextCode")]
        public StatusResponse GetNextCode([FromQuery] string maCounter)
        {
            return counterService.GetNextCode(maCounter);
        }

        //A_GetCongto(ByVal maCongTo As String)
        [HttpGet("GetCounter")]
        public StatusResponse GetCounter([FromQuery] string maCounter)
        {
            return counterService.GetCounter(maCounter);
        }

        // btnF6_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        [HttpDelete("RemoveCounter")]
        public StatusResponse RemoveCounter([FromQuery] string maCounter)
        {
            return counterService.RemoveCounter(maCounter);
        }
    }
}
