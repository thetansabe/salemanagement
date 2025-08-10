using ERP.Counter.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using ERP.Base;

namespace ERP.Counter.Api
{
    public class BasicController<TEntity>: IBasicController<TEntity> where TEntity: class
    {
        protected readonly IService<TEntity> currentService;

        public BasicController(IService<TEntity> iService)
        {
            currentService = iService;
        }
        [HttpGet("GetAll")]
        public IEnumerable<TEntity> GetAll()
        {
            return currentService.GetAll();
        }
    }
}
