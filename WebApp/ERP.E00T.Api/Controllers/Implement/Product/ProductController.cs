using ERP.Base;
using ERP.DataModel;
using ERP.E00T.Service;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ERP.E00T.Api.Controllers
{
    [ApiController]
    [Route("Product")]
    public class ProductController : BasicController<E00T_Product>, IProductController
    {
        public ProductController(IService<E00T_Product> iProductService) : base(iProductService)
        {

        }

        [HttpPost]
        [Route("Add")]
        public ProductWUnit Add(string productName, string unitName)
        {
            ProductService productService = currentService as ProductService;
            return productService.Add(productName, unitName);
        }

        [HttpDelete]
        [Route("DeleteOneCustom")]
        public void DeleteCustom(Guid productId)
        {
            ProductService productService = currentService as ProductService;
            bool status = productService.DeleteCustom(productId);
        }

        [HttpGet]
        [Route("GetAllCustom")]
        public IEnumerable<ProductWUnit> GetAllCustom()
        {
            ProductService productService = currentService as ProductService;
            return productService.GetAllCustom();
        }

        [HttpGet]
        [Route("GetOneCustom")]
        public ProductWUnit GetOneCustom(Guid productId, int unitId)
        {
            ProductService productService = currentService as ProductService;
            return productService.Get(productId, unitId);
        }

        [HttpPut]
        [Route("UpdateOneCustom")]
        public ProductWUnit UpdateCustom([FromBody] ProductWUnit pToUpdate)
        {
            ProductService productService = currentService as ProductService;
            var pUpdated = productService.UpdateCustom(pToUpdate);
            return pUpdated;
        }

    }

}
