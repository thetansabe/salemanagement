using ERP.Base;
using ERP.DataModel;
using ERP.E00T.Repo;

namespace ERP.E00T.Service
{

    public class ProductWUnit
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public string? PartnerCode { get; set; }
        public string PartnerName { get; set; }
        public string? CatCode { get; set; }
        public string CatName { get; set; }


    }
    public class ProductService : Service<E00T_Product>, IProductService
    {
        private IProductRepository _productRepository;
        public ProductService(IUnitOfWork<E00T_Product> iUoW) : base(iUoW)
        {
            if (iUoW.EntityRepository<ProductRepository>() is IRepository<E00T_Product> productRepository)
            {
                _productRepository = productRepository as IProductRepository;
            }
        }

        public ProductWUnit Add(string productName, string unitName)
        {
            E00T_Product productToAdd;
            E00T_ProductUnit unitToAdd;
            E00T_Cat catToFind;
            E00T_Partner partnerToFind;
            try
            {
                int count = this.UoW.context.Set<E00T_Product>().Count();
                string id2 = $"PRO-{count.ToString("D7")}";
                productToAdd = this._productRepository.Add(productName: productName, productNameAlt: productName, prodId2: id2);

                UnitOfWork<E00T_ProductUnit> UoWProductUnit = new(this.UoW.context);
                UnitOfWork<E00T_Cat> UoWCat = new(this.UoW.context);
                UnitOfWork<E00T_Partner> UoWPartner = new(this.UoW.context);

                unitToAdd = (UoWProductUnit.EntityRepository<ProductUnitRepository>() as IProductUnitRepository).AddWithProductId(productToAdd.Id,
                                                                                                                                      unitName);

                catToFind = (UoWCat.EntityRepository<CatRepository>() as ICatRepository).Find(c => c.Code == "ID000" && c.Type == "Prod")
                                                                                            .SingleOrDefault();

            }
            catch (Exception ex)
            {
                return null;
            }


            ProductWUnit pToReturn = new ProductWUnit();
            pToReturn.ProductId = productToAdd.Id;
            pToReturn.ProductName = productToAdd.ProdName;

            pToReturn.UnitId = unitToAdd.UnitID;
            pToReturn.UnitName = unitToAdd.UnitName;

            pToReturn.PartnerCode = "ID000";
            pToReturn.PartnerName = "Cty iNet Solutions";

            pToReturn.CatCode = catToFind.Code;
            pToReturn.CatName = catToFind.Name;

            return pToReturn;
        }

        public IEnumerable<ProductWUnit> GetAllCustom()
        {
            UnitOfWork<E00T_ProductUnit> UoWProductUnit = new(this.UoW.context);
            UnitOfWork<E00T_Cat> UoWCat = new(this.UoW.context);
            UnitOfWork<E00T_Partner> UoWPartner = new(this.UoW.context);

            var pUnitLst = UoWProductUnit.EntityRepository<ProductUnitRepository>().GetAll();
            var catLst = UoWCat.EntityRepository<CatRepository>().GetAll();
            //var partnerLst = UoWPartner.EntityRepository<PartnerRepository>().GetAll();
            var result =  (from p in this._productRepository.GetAll()
                          join pU in pUnitLst on p.Id equals pU.ProdId
                          join cat in catLst on p.ProdCat equals cat.Code where cat.Type == "Prod"
                          //join partner in partnerLst on p.SupplierID equals partner.PartnerCode
                          select new ProductWUnit()
                          {
                              ProductId = p.Id,
                              ProductName = p.ProdName,
                              UnitId = pU.UnitID,
                              UnitName = pU.UnitName,
                              PartnerName = "Công Ty iNetSolutions",
                              CatName = cat.Name
                          }).ToList();

            return result;

        }
    
        public ProductWUnit Get(Guid productId, int unitId)
        {
            UnitOfWork<E00T_ProductUnit> UoWProductUnit = new(this.UoW.context);
            E00T_Product product = UoW.EntityRepository<ProductRepository>()
                                  .Get(productId);
            E00T_ProductUnit productUnit = UoWProductUnit.EntityRepository<ProductUnitRepository>().Find(pU => pU.ProdId == productId && pU.UnitID == unitId).SingleOrDefault();
            ProductWUnit result = new ProductWUnit()
            {
                ProductId = productId,
                UnitId = unitId,
                ProductName = product.ProdName,
                UnitName = productUnit.UnitName,
                CatName = "Nhóm hàng hóa mặc định",
                PartnerName = "Công Ty iNetSolutions",
                PartnerCode = "ID000",
                CatCode = "ID000"
            };
            return result;

        }

        public ProductWUnit UpdateCustom(ProductWUnit pToUpdate)
        {
            IProductUnitRepository pUnitRepository = new ProductUnitRepository();
            UnitOfWork<E00T_ProductUnit> UoWProductUnit = new(this.UoW.context);
            if(UoWProductUnit.EntityRepository<ProductUnitRepository>() is IRepository<E00T_ProductUnit> tempProductUnitRepo) {
                pUnitRepository = tempProductUnitRepo as IProductUnitRepository;
            }

            var updatedPUnit = pUnitRepository.Update(pToUpdate.ProductId, pToUpdate.UnitId, pToUpdate.UnitName);
            var updatedP = _productRepository.Update(pToUpdate.ProductId, pToUpdate.ProductName);
            ProductWUnit result = new ProductWUnit()
            {
                ProductId = updatedP.Id,
                UnitId = updatedPUnit.UnitID,
                ProductName = updatedP.ProdName,
                UnitName = updatedPUnit.UnitName,
                CatName = "Nhóm hàng hóa mặc định",
                PartnerName = "Công Ty iNetSolutions",
                PartnerCode = "ID000",
                CatCode = "ID000"
            };
            return result;

        }

        public bool DeleteCustom(Guid pDelId)
        {
            var pToDel = _productRepository.Get(pDelId);
            var result = _productRepository.Remove(pToDel);
            return result;
        }
    }

}
