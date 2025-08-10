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
    [Route("District")]
    public class DistrictController : BasicController<E00T_District>, IDistrictController
    {
        public DistrictController(IService<E00T_District> iService)
            :base(iService)
        {

        }
    }
}
