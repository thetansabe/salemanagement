using ERP.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP.E00T.Service;
using Microsoft.AspNetCore.Mvc;
using ERP.Base;
using Microsoft.AspNetCore.Authorization;

namespace ERP.E00T.Api
{
    public class BasicController<TEntity>: IBasicController<TEntity> where TEntity: class
    {
        protected readonly IService<TEntity> currentService;

        public BasicController(IService<TEntity> iService)
        {
            currentService = iService;
        }

        [HttpGet("GetAll")]
        //[Authorize(Policy = "E00T_ALL")]
        public IEnumerable<TEntity> GetAll()
        {
            return currentService.GetAll();
        }
    }
}
