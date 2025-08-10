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
    public class GioiThieuCTController : BasicController<E00T_GioiThieu_CT>, IGioiThieuCTController
    {
        public GioiThieuCTController(IService<E00T_GioiThieu_CT> iService) : base(iService)
        {

        }

        [HttpPost]
        [Route("Delete")]
        public void Delete(Guid id)
        {
            GioiThieuCTService gioiThieuCTService = (GioiThieuCTService)this.currentService;
            gioiThieuCTService.Delete(id);
        }


        [HttpGet]
        [Route("GetOneItem")]
        public E00T_GioiThieu_CT GetOneItem(Guid id)
        {
            GioiThieuCTService gioiThieuCTService = this.currentService as GioiThieuCTService;
            var result = gioiThieuCTService.GetOneItem(id);
            return result;

        }
    }
}
