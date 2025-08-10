using ERP.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP.E00T.Service;
using Microsoft.AspNetCore.Mvc;
using ERP.Base;

namespace ERP.E00T.Api
{
    [ApiController]
    [Route("GioiThieu")]
    public class GioiThieuController : BasicController<E00T_GioiThieu>, IGioiThieuController
    {
        public GioiThieuController(IService<E00T_GioiThieu> iService)
            : base(iService)
        {

        }


        //public new IEnumerable<E00tGioiThieu> GetAll()
        //{
        //    return (IEnumerable<E00tGioiThieu>)(GioiThieuService)currentService.GetAll();
        //}


        [HttpGet]
        [Route("GetOneItem")]
        public E00T_GioiThieu GetOneItem(Guid id)
        {
            GioiThieuService gioiThieuService = currentService as GioiThieuService;
            var gioiThieu = gioiThieuService.GetOneItem(id);
            return gioiThieu;
        }
    }
}
