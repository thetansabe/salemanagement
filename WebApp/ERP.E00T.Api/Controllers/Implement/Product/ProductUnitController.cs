using ERP.Base;
using ERP.DataModel;
using ERP.E00T.Api.Controllers.Interface.Product;
using ERP.E00T.Service;
using Microsoft.AspNetCore.Mvc;

namespace ERP.E00T.Api.Controllers.Implement.Product
{
    [ApiController]
    [Route("ProductUnit")]
    public class ProductUnitController : BasicController<E00T_ProductUnit>,IProductUnitController
    {
        public ProductUnitController(IService<E00T_ProductUnit> iProductUnitService) : base(iProductUnitService)
        {

        }

        [HttpPost]
        [Route("AddWithProductId")]
        public void AddWithProductId(Guid prodId, string unitName)
        {
            ProductUnitService customProductUnitService = this.currentService as ProductUnitService;
            customProductUnitService.AddWithProductId(prodId, unitName);
        }

        [HttpGet]
        [Route("GetAllByProduct")]
        public IEnumerable<E00T_ProductUnit> GetUnitList(Guid productId)
        {
            ProductUnitService customProductService = this.currentService as ProductUnitService;
            var unitList = customProductService.GetUnitList(productId);
            return unitList;
        }
    }
}
