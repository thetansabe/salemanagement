using ERP.DataModel;
using ERP.E00T.Repo;
using ERP.Base;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;

namespace ERP.E00T.Service
{
    public class ItemForAdd
    {
        public string PriceId { get; set; }
        public string ProdId { get; set; }
        public string UnitId { get; set; }
        public string CurrencyId { get; set; }
        public int Vat { get; set; }
        public float Price1 { get; set; }
        public float Price2 { get; set; }
        public float Price3 { get; set; }
        public float Discount { get; set; }
        public float DisPayment { get; set; }
        public bool AllowEdit { get; set; }
    }

    //Add new price table info
    public class InfoForAdd
    {
        public string id { get; set; }
        public string priceName { get; set; }
        public string priceNameE { get; set; }
        public string priceNameO { get; set; }
        public string prodCat { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public bool def { get; set; }
        public bool noUse { get; set; }
        public string priceDefault { get; set; }
        public bool allowEdit { get; set; }
        public bool vat { get; set; }
        public string applyCustKind { get; set; }
    }

    public class ItemUiInfo
    {
        public string? priceId { get; set; }
        public string primeId { get; set; }
        public string id { get; set; } //product id

        public string name { get; set; }

        public string unit { get; set; }

        public string currency { get; set; }

        public int? vatRate { get; set; }

        public double? price { get; set; }

        public double? discount { get; set; }

        public double? disPayment { get; set; }

        public bool? allowEdit { get; set; }

        public string id2 { get; set; } //product id2
    }

    public class HangHoa_ForCreate
    {
        public string ProdID { get; set; }

        public string ProdName { get; set; }

        public string ProdCatName { get; set; }

        public int? UnitID { get; set; }

        public string? UnitName { get; set; }
    }

    public class PriceItem_Info
    {
        public string PriceID { get; set; }
        public string PriceName { get; set; }
        public double Price1 { get; set; }
        public double Price2 { get; set; }

        public double Price3 { get; set; }

        public string PriceDefault { get; set; }

        public bool? AllowEdit { get; set; }
    }

    public class AllPriceItem_Info
    {
        public string ProdID { get; set; }
        public string PriceID { get; set; }

        public string PriceName { get; set; }

        public double? Price { get; set; }

        public double? Discount { get; set; }

        public double? DiscPayment { get; set; }
    }

    public class PriceTableService : Service<E00T_PriceTable_Info>, IPriceTableService
    {
        private IPriceTableRepository _priceTableRepo;

        public PriceTableService(IUnitOfWork<E00T_PriceTable_Info> iUoW)
            : base(iUoW)
        {
            if (iUoW.EntityRepository<PriceTableRepository>() is IRepository<E00T_PriceTable_Info> priceTableRepository)
            {
                _priceTableRepo = priceTableRepository as IPriceTableRepository;
            }
        }

        // // // // // E00M_PriceTable.vb
        //Public Sub SetDefault_Price(ByVal PriceCode As String, ByVal ProdCat As String)
        public string SetDefault_Price(string priceCode, string prodCat)
        {
            try
            {
                var all = UoW.EntityRepository<PriceTableRepository>().GetAll();

                if (!all.Any()) return "No item was found!";

                foreach (var info in all)
                {
                    if (info.Id == Guid.Parse(priceCode) && info.ProdCat == prodCat)
                        info.Default = true;
                    else
                        info.Default = false;
                }

                if (UoW.EntityRepository<PriceTableRepository>().UpdateRange(all))
                    return "SetDefault_Price successfully";

                return "SetDefault_Price failed";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        //GetOneItem_PriceTable(ByRef dtInfo As DataTable, ByRef dtItem As DataTable, ByVal ID As String)
        public E00T_PriceTable_Info GetOneItem_PriceTable(string id)
        {
            var res = UoW.EntityRepository<PriceTableRepository>().Get(Guid.Parse(id));
            return res;
        }

        //GetOneItem_PriceTableList(ByVal Code As String, ByVal Name As String, ByVal FormDate As Date, ByVal ToDate As Date, ByVal Lang As String) As DataTable
        public E00T_PriceTable_Info GetOneItem_PriceTableList(string priceId, string priceName, DateTime fromDate, DateTime toDate, string lang)
        {
            List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", SqlDbType.DateTime2) { Value = fromDate },
                    new SqlParameter("@ToDate", SqlDbType.DateTime2) { Value = toDate },
                    new SqlParameter("@PriceID", SqlDbType.NVarChar) { Value = priceId },
                    new SqlParameter("@PriceName", SqlDbType.NVarChar) { Value = priceName },
                    new SqlParameter("@Lang", SqlDbType.NVarChar) { Value = lang },
                };

            string sql = "exec E00S_PriceTable_GetList @FromDate, @ToDate, @PriceID, @PriceName, @Lang";
            return UoW.EntityRepository<PriceTableRepository>().Generic_ExcSql_GetOne(parameters, sql);
        }

        //CheckInvalid_PriceTable(ByVal PriceID As String, ByVal TuNgay As Date, ByVal DenNgay As Date, ByVal CustKind As String, ByVal NoUse As Boolean) As DataTable
        public IEnumerable<E00T_PriceTable_Info> CheckInvalid_PriceTable(string priceId, DateTime fromDate, DateTime toDate, string applyCustKind, bool isNoUse)
        {
            try
            {

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@TuNgay", SqlDbType.DateTime2) { Value = fromDate },
                    new SqlParameter("@DenNgay", SqlDbType.DateTime2) { Value = toDate },
                    new SqlParameter("@PriceID", SqlDbType.UniqueIdentifier) { Value = Guid.Parse(priceId) },
                    new SqlParameter("@ApplyCustKind", SqlDbType.NVarChar) { Value = applyCustKind },
                    new SqlParameter("@NoUsed", SqlDbType.Bit) { Value = isNoUse },

                };

                string sql = "exec E00S_PriceTable_CheckInvalid @PriceID, @TuNgay, @DenNgay, @ApplyCustKind, @NoUsed";

                return UoW.EntityRepository<PriceTableRepository>().Generic_ExcSql_Many(parameters, sql);
            }
            catch (Exception ex)
            {
                return new List<E00T_PriceTable_Info>();
            }
        }

        //UpdateNoUse_PriceTable(ByVal PriceID As String)
        public string UpdateNoUse_PriceTable(string priceId)
        {
            try
            {
                var item = UoW.EntityRepository<PriceTableRepository>().Get(Guid.Parse(priceId));

                if (item == null) return "Cannot find item";

                item.NoUse = true;
                var res = UoW.EntityRepository<PriceTableRepository>().Update(item);

                return "UpdateNoUse_PriceTable successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //A_DelPrice(ByVal PriceID As String)
        public string A_DelPrice(string priceId)
        {
            try
            {
                var info = UoW.EntityRepository<PriceTableRepository>().Get(Guid.Parse(priceId));

                if (info == null) return "PriceTable_Info not found ID";

                if (UoW.EntityRepository<PriceTableRepository>().Remove(info))
                {
                    UnitOfWork<E00T_PriceTable_Item> priceItemUOW = new UnitOfWork<E00T_PriceTable_Item>(UoW.context);
                    var item = priceItemUOW.EntityRepository<PriceTableItemRepository>().Get(Guid.Parse(priceId));

                    if (item == null) return "PriceTable_Item not found ID";
                    return "DelPrice successfully";
                }

                return "Failed to remove PriceTable_Info";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //A_GetDSHangHoa_ForCreate()
        public IEnumerable<HangHoa_ForCreate> A_GetDSHangHoa_ForCreate()
        {
            try
            {
                UnitOfWork<E00T_Product> productUoW = new(UoW.context);
                UnitOfWork<E00T_ProductUnit> productUnitUoW = new(UoW.context);
                UnitOfWork<E00T_Cat> catUoW = new(UoW.context);

                var products = productUoW.EntityRepository<ProductRepository>().GetAll();
                var productUnits = productUnitUoW.EntityRepository<ProductUnitRepository>().GetAll();
                var cats = catUoW.EntityRepository<CatRepository>().GetAll();

                var res = from a in products
                          join b in 
                            productUnits.Where(x => x.ReportUnit == true) 
                            on a.Id.ToString() 
                            equals b.ProdId.ToString() into prodUnits
                          from b in prodUnits.DefaultIfEmpty()
                          join c in cats.Where(x => x.Type == "Prod") 
                            on a.ProdCat equals c.Code into catNames
                          from c in catNames.DefaultIfEmpty()
                          where a.IsUse == 1
                          orderby a.Id
                          select new HangHoa_ForCreate()
                          {
                              ProdID = a.Id.ToString(),
                              ProdName = a.ProdName,
                              ProdCatName = c.Name,
                              UnitID = b?.UnitID,
                              UnitName = b?.UnitName
                          };

                return res;
            }
            catch (Exception)
            {
                // error means not found items -> return empty list
                return new List<HangHoa_ForCreate>();
            }
        }

        //A_GetDSUnitOfProd(Optional ByVal ProdID As String = "")
        public IEnumerable<E00T_ProductUnit> A_GetDSUnitOfProd(string prodId)
        {
            UnitOfWork<E00T_Product> productUoW = new(UoW.context);
            UnitOfWork<E00T_ProductUnit> productUnitUoW = new(UoW.context);

            var products = productUoW.EntityRepository<ProductRepository>().GetAll();
            var productUnits = productUnitUoW.EntityRepository<ProductUnitRepository>().GetAll();

            var res = from b in productUnits
                      join a in products on b.ProdId.ToString() equals a.Id.ToString() into g
                      from a in g.DefaultIfEmpty()
                      where a != null && a.IsUse == 1 && b.ProdId.ToString() == prodId
                      orderby b.UnitID
                      select new E00T_ProductUnit
                      {
                          UnitID = b.UnitID,
                          UnitName = b.UnitName,
                      };

            return res;
        }

        // CHECKUNIT_INVALID(ByVal ProdID As String, ByVal UnitID As String)
        public bool Checkunit_Invalid(Guid prodId, int unitId)
        {
            UnitOfWork<E00T_ProductUnit> productUnitUoW = new(UoW.context);

            var productUnits = productUnitUoW
                   .EntityRepository<ProductUnitRepository>()
                   .GetAll()
                   .Where(u => u.ProdId == prodId && u.UnitID == unitId);

            if (productUnits.Any())
                return true;

            return false;
        }

        // // // // // E00C_Price_Support.vb
        //NOTDONE - Public Function A_GetCodeName_LoaiGia(Optional ByVal lang As EV_Enum.EvEnums.A_Language = EV_Enum.EvEnums.A_Language.Vietnamese) As DataTable

        //A_GetPrice_ByProductID(ByVal ProdID As String, Optional ByVal lang As String = "v") As DataTable
        public IEnumerable<PriceItem_Info> GetPrice_ByProductID(string prodId, string lang = "v")
        {
            string priceName = lang.ToLower() switch
            {
                "v" => "PriceName",
                "e" => "PriceNameE",
                "o" => "PriceNameO",
                _ => ""
            };

            var infos = UoW.EntityRepository<PriceTableRepository>().GetAll();

            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);
            var items = itemUoW.EntityRepository<PriceTableItemRepository>().GetAll();

            var res = (
                from a in items
                join b in infos on a.PriceID equals b.Id.ToString() into abJoin
                from ab in abJoin.DefaultIfEmpty()
                where ab != null && ab.NoUse == false && a.ProdID == prodId
                orderby ab.Default descending
                select new PriceItem_Info()
                {
                    PriceID = a.PriceID,
                    PriceName = priceName == "" ? null :
                                priceName == "PriceName" ? ab.PriceName :
                                priceName == "PriceNameE" ? ab.PriceNameE :
                                ab.PriceNameO,
                    Price1 = a.Price1 ?? 0,
                    Price2 = a.Price2 ?? 0,
                    Price3 = a.Price3 ?? 0
                });

            return res;
        }

        //A_GetAllPrice_ProductID(ByVal ProdID As String, ByVal UnitID As String, Optional ByVal lang As String = "v") As DataTable
        public IEnumerable<AllPriceItem_Info> GetAllPrice_ProductID(string prodId, string unitId, string lang = "v")
        {
            var infos = UoW.EntityRepository<PriceTableRepository>().GetAll();

            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);
            var items = itemUoW.EntityRepository<PriceTableItemRepository>().GetAll();

            var result = from info in infos
                         join item in items on info.Id.ToString() equals item.PriceID into itemJoin
                         from j in itemJoin
                         where j.ProdID == prodId && j.UnitID == unitId && info.NoUse == false
                         select new AllPriceItem_Info()
                         {
                             ProdID = j.ProdID ?? null,
                             PriceID = j.PriceID ?? null,
                             PriceName = (from p in infos
                                          where p.Id.ToString() == info.Id.ToString()
                                          select lang == "v" ? p.PriceName : lang == "e" ? p.PriceNameE : p.PriceNameO).FirstOrDefault(),
                             Price = (j == null ? null :
                                      info.PriceDefault == "Price1" ? j.Price1 :
                                      info.PriceDefault == "Price2" ? j.Price2 :
                                      info.PriceDefault == "Price3" ? j.Price3 : null),
                             Discount = j.Discount ?? null,
                             DiscPayment = j.DisPayment ?? null
                         };

            return result;

        }

        //Public Function A_GetPrice_ByProductID_ByPriceCode(ByVal PriceID As String, ByVal ProdID As String, Optional ByVal lang As String = "v") As DataTable
        public IEnumerable<PriceItem_Info> GetPrice_ByProductID_ByPriceCode(string priceId, string prodId, string lang = "v")
        {
            string priceName = lang.ToLower() switch
            {
                "v" => "PriceName",
                "e" => "PriceNameE",
                "o" => "PriceNameO",
                _ => ""
            };

            var infos = UoW.EntityRepository<PriceTableRepository>().GetAll();

            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);
            var items = itemUoW.EntityRepository<PriceTableItemRepository>().GetAll();

            var res = (
                from a in items
                join b in infos on a.PriceID equals b.Id.ToString() into abJoin
                from ab in abJoin.DefaultIfEmpty()
                where ab != null && ab.NoUse == false && a.ProdID == prodId && a.PriceID == priceId
                orderby ab.Default descending
                select new PriceItem_Info()
                {
                    PriceID = a.PriceID,
                    PriceName = priceName == "" ? null :
                                priceName == "PriceName" ? ab.PriceName :
                                priceName == "PriceNameE" ? ab.PriceNameE :
                                ab.PriceNameO,
                    Price1 = a.Price1 ?? 0,
                    Price2 = a.Price2 ?? 0,
                    Price3 = a.Price3 ?? 0
                });

            return res;
        }

        //Public Sub A_GetPriceTable(ByVal PriceID As String, ByRef dtInfo As DataTable, ByVal dtItem As DataTable, Optional ByVal lang As String = "v")
        public IEnumerable<string> GetPriceTable(string priceId, string lang = "v")
        {
            lang = lang.ToLower();

            UnitOfWork<E00T_Product> productUoW = new(UoW.context);
            var products = productUoW.EntityRepository<ProductRepository>().GetAll();

            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);
            var items = itemUoW.EntityRepository<PriceTableItemRepository>().GetAll();

            string outStr = "";

            var res = from a in items
                      join b in products on a.ProdID equals b.Id.ToString() into joined
                      from j in joined.DefaultIfEmpty()
                      where a.PriceID == priceId
                      select outStr = (lang == "v" ? j.ProdName :
                                      lang == "e" ? j.ProdNameE :
                                      lang == "o" ? j.ProdNameO : null);
            return res;
        }

        //Public Sub A_GetPriceTable(ByVal PriceID As String, ByVal NoUse As Integer, ByRef dtInfo As DataTable, ByVal dtItem As DataTable, Optional ByVal lang As String = "v")
        public IEnumerable<E00T_PriceTable_Info> GetPriceTable_NoUse_Info(string priceId, bool noUse)
        {
            var res = UoW
                        .EntityRepository<PriceTableRepository>()
                        .GetAll()
                        .Where(info => info.Id.ToString() == priceId && info.NoUse == noUse);

            return res;
        }

        public IEnumerable<HangHoa_ForCreate> GetPriceTable_ProCat(string priceId, string lang = "v")
        {
            lang = lang.ToLower();

            UnitOfWork<E00T_Product> productUoW = new(UoW.context);
            var products = productUoW.EntityRepository<ProductRepository>().GetAll();

            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);
            var items = itemUoW.EntityRepository<PriceTableItemRepository>().GetAll();

            var res = from a in items
                      join b in products on a.ProdID equals b.Id.ToString() into joined
                      from j in joined.DefaultIfEmpty()
                      where a.PriceID == priceId
                      select new HangHoa_ForCreate()
                      {
                          ProdName = (lang == "v" ? j.ProdName :
                                      lang == "e" ? j.ProdNameE :
                                      lang == "o" ? j.ProdNameO : null),
                          ProdCatName = j.ProdCat
                      };
            return res;
        }

        //A_CodeName_PriceTable(Optional ByVal lang As String = "v") As DataTable
        public IEnumerable<PriceItem_Info> CodeName_PriceTable(string lang = "v")
        {
            lang = lang.ToLower();

            var infos = UoW.EntityRepository<PriceTableRepository>().GetAll();

            var res = (from info in infos
                       orderby info.Default descending
                       select new PriceItem_Info()
                       {
                           PriceID = info.Id.ToString(),
                           PriceName = (lang == "v" ? info.PriceName ?? "" :
                                    lang == "e" ? info.PriceNameE ?? "" :
                                    lang == "o" ? info.PriceNameO ?? "" :
                                    info.PriceName ?? "")
                       }).ToList();

            if (res.Count < 2)
                res.Add(new PriceItem_Info { PriceID = "", PriceName = "" });

            return res;
        }

        //Public Sub GetPriceDefault(ByRef PriceDefault As Decimal, ByRef AllowEdit As Boolean, ByVal ProdID As String, ByVal UnitID As String)
        public PriceItem_Info GetPriceDefault(string prodId, string unitId)
        {
            var infos = UoW.EntityRepository<PriceTableRepository>().GetAll();

            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);
            var items = itemUoW.EntityRepository<PriceTableItemRepository>().GetAll();

            var res = (from a in items
                       join b in infos on a.PriceID equals b.Id.ToString() into bJoin
                       from b in bJoin.DefaultIfEmpty()
                       where b.Default == true && b.NoUse == false && a.ProdID == prodId && a.UnitID == unitId
                       select new PriceItem_Info()
                       {
                           PriceID = a.PriceID,
                           Price1 = a.Price1 ?? 0,
                           Price2 = a.Price2 ?? 0,
                           Price3 = a.Price3 ?? 0,
                           PriceDefault = b.PriceDefault,
                           AllowEdit = b.AllowEdit
                       })
                        .FirstOrDefault();

            return res;
        }

        //Public Sub GetPriceDefault_New(ByVal ProdID As String, ByVal UnitID As String, ByRef PriceDefault As Decimal, ByRef AllowEdit As Boolean)
        public PriceItem_Info GetPriceDefault_New(string prodId, string unitId)
        {
            var infos = UoW.EntityRepository<PriceTableRepository>().GetAll();

            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);
            var items = itemUoW.EntityRepository<PriceTableItemRepository>().GetAll();

            var res = (from a in items
                       join b in infos on a.PriceID equals b.Id.ToString() into bJoin
                       from b in bJoin.DefaultIfEmpty()
                       where b.Default == true && b.NoUse == false && a.ProdID == prodId && a.UnitID == unitId
                       select new PriceItem_Info()
                       {
                           PriceID = a.PriceID,
                           Price1 = a.Price1 ?? 0,
                           Price2 = a.Price2 ?? 0,
                           Price3 = a.Price3 ?? 0,
                           PriceDefault = b.PriceDefault ?? null,
                           AllowEdit = b.AllowEdit
                       })
                       .FirstOrDefault();

            if (res == null)
                res = new PriceItem_Info()
                {
                    PriceDefault = null,
                    AllowEdit = true
                };
            else
            {
                if (res.PriceDefault == null)
                    res.AllowEdit = true;
                else
                    if (res.AllowEdit == null) res.AllowEdit = true;
            }

            return res;
        }

        //Public Function PriceTable_GetPrice(ByVal ProdID As String, ByVal UnitID As String, ByVal CustID As String, Optional ByRef PriceDefault As Decimal = 0, Optional ByRef AllowEdit As Boolean = True) As DataRow
        //Public Function PriceTable_GetPrice_ByCurrency(ByVal ProdID As String, ByVal UnitID As String, ByVal CustID As String, Optional ByRef PriceDefault As Decimal = 0, Optional ByRef AllowEdit As Boolean = True, Optional ByVal CurrencyID As String = "VND") As DataRow
        public PriceItem_Info PriceTable_GetPrice(string prodId, string unitId, string custId, string currency = "VND")
        {
            List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@CustID", SqlDbType.NVarChar) { Value = custId },
                    new SqlParameter("@ProdID", SqlDbType.NVarChar) { Value = prodId },
                    new SqlParameter("@UnitID", SqlDbType.NVarChar) { Value = unitId },
                    new SqlParameter("@CurrencyID", SqlDbType.NVarChar) { Value = currency.ToUpper() },
                };

            string sql = $"E00S_PriceTable_GetPrice_ByCurrency @CustID, @ProdID, @UnitID, @CurrencyID";

            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);
            var item = itemUoW.EntityRepository<PriceTableItemRepository>().Generic_ExcSql_GetOne(parameters, sql);

            PriceItem_Info res = null;

            if (item != null)
            {
                res = new PriceItem_Info()
                {
                    PriceDefault = item.Price1.ToString(),
                    AllowEdit = item.AllowEdit
                };
            }
            else
            {
                res = new PriceItem_Info()
                {
                    PriceDefault = null,
                    AllowEdit = false
                };
            }

            return res;
        }

        //Public Function PriceTable_GetPriceDefault() As String
        public string PriceTable_GetPriceDefault()
        {
            var res = UoW.EntityRepository<PriceTableRepository>()
                         .GetAll()
                         .Where(info => (bool)(info.Default = true && info.NoUse == false)).FirstOrDefault();

            return res.PriceDefault ?? "";
        }

        public E00T_PriceTable_Info Add_PriceTable(string priceId, string priceName, string priceNameE, string priceNameO, string prodCat, DateTime fromDate, DateTime toDate, bool def, bool noUse, string priceDefault, bool allowEdit, bool vat, string custKind)
        {
            return UoW.EntityRepository<PriceTableRepository>()
                .Add(new E00T_PriceTable_Info()
                {
                    Id = Guid.Parse(priceId),
                    PriceName = priceName,
                    PriceNameE = priceNameE,
                    PriceNameO = priceNameO,
                    ProdCat = prodCat,
                    FromDate = fromDate,
                    ToDate = toDate,
                    Default = def,
                    NoUse = noUse,
                    PriceDefault = priceDefault,
                    AllowEdit = allowEdit,
                    VAT = vat,
                    ApplyCustKind = custKind,
                    CreatedDate = DateTime.Now,
                    CreatedBy = 1,
                    ModifiedDate = DateTime.Now,
                    ModifiedBy = 1
                });
        }

        public E00T_PriceTable_Item Add_Item(string priceId, string prodId, string unitId, string currencyId, int vat, float price1, float price2, float price3, float discount, float disPayment, bool allowEdit)
        {
            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);
            var foundItems = itemUoW
                   .EntityRepository<PriceTableItemRepository>()
                   .Find(item => item.PriceID == priceId 
                                && item.ProdID == prodId 
                                && item.CurrencyID.ToUpper() == currencyId.ToUpper());

            if (foundItems.Any()) return null;

            return itemUoW
                .EntityRepository<PriceTableItemRepository>()
                .Add(new E00T_PriceTable_Item()
                {
                    Id = Guid.NewGuid(),
                    PriceID = priceId,
                    ProdID = prodId,
                    UnitID = unitId,
                    CurrencyID = currencyId.ToUpper(),
                    VAT = vat,
                    Price1 = price1,
                    Price2 = price2,
                    Price3 = price3,
                    Discount = discount,
                    DisPayment = disPayment,
                    AllowEdit = allowEdit,
                    CreatedDate = DateTime.Now,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    ModifiedDate = DateTime.Now
                });
        }

        public IEnumerable<E00T_PriceTable_Item> GetAllItemByPriceId(string priceId)
        {
            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);

            return itemUoW
                   .EntityRepository<PriceTableItemRepository>()
                   .Find(item => item.PriceID == priceId);

        }

        //

        public IEnumerable<ItemUiInfo> GetItemForUi(string prodId)
        {
            var itemsForCreate = A_GetDSHangHoa_ForCreate();

            var defaultItemForCreate = itemsForCreate.Where(item => item.ProdID == prodId).FirstOrDefault();

            if (defaultItemForCreate == null) { return null; }

            var itemUiInfos = new List<ItemUiInfo>();

            foreach (var currency in new[] { "VND", "USD", "EUR" })
            {
                var itemUiInfo = new ItemUiInfo
                {
                    id = prodId,
                    name = defaultItemForCreate.ProdName,
                    unit = defaultItemForCreate.UnitName,
                    currency = currency,
                    vatRate = 0,
                    price = 0,
                    discount = 0,
                    disPayment = 0,
                    allowEdit = true
                };
                itemUiInfos.Add(itemUiInfo);
            }

            return itemUiInfos;
        }
        
        //[INUSE] get price item => onInit render
        public IEnumerable<ItemUiInfo> GetItemForUiByPriceId(string priceId)
        {
            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);

            var priceTableItems = itemUoW
                   .EntityRepository<PriceTableItemRepository>()
                   .Find(item => item.PriceID == priceId);

            if (priceTableItems == null) return null;
            List<ItemUiInfo> itemUiInfos = new();

            UnitOfWork<E00T_Product> productUoW = new(UoW.context);
            var products = productUoW.EntityRepository<ProductRepository>()
                                     .GetAll();


            var res = from item in priceTableItems
                      join product in products
                      on item.ProdID equals product.Id.ToString()
                      select new ItemUiInfo
                      {
                          id = product.Id.ToString(),
                          name = product.ProdName,
                          unit = item.UnitID,
                          currency = item.CurrencyID.ToUpper(),
                          vatRate = item.VAT,
                          price = item.Price1,
                          discount = item.Discount,
                          disPayment = item.DisPayment,
                          allowEdit = item.AllowEdit,
                          primeId = item.Id.ToString(),
                          priceId = priceId,
                          id2 = product.ProdID2
                      };

            return res;
        }

        public E00T_PriceTable_Info UpdatePriceInfo(InfoForAdd model)
        {
            var newInfo = UoW.EntityRepository<PriceTableRepository>()
                             .Find(info => info.Id.ToString() == model.id).FirstOrDefault();
            if(newInfo == null) { return null; }
            newInfo.PriceName = model.priceName;
            newInfo.PriceNameE = model.priceNameE;
            newInfo.PriceNameO = model.priceNameO;
            newInfo.ProdCat = model.prodCat;
            newInfo.FromDate = DateTime.Parse(model.fromDate);
            newInfo.ToDate = DateTime.Parse(model.toDate);
            newInfo.NoUse = model.noUse;
            newInfo.Default = model.def;
            newInfo.PriceDefault = model.priceDefault;
            newInfo.VAT = model.vat;
            newInfo.ApplyCustKind = model.applyCustKind;
            newInfo.ModifiedDate = DateTime.Now;

            return UoW.EntityRepository<PriceTableRepository>()
                .Update(newInfo);
        }

        public E00T_PriceTable_Item UpdatePriceItem(ItemUiInfo newItem)
        {
            var ItemUoW = new UnitOfWork<E00T_PriceTable_Item>(UoW.context);
            var item = ItemUoW.EntityRepository<PriceTableItemRepository>()
                              .Find(item => item.Id.ToString() == newItem.primeId)
                              .FirstOrDefault();

            if (item == null) return null;

            //item.UnitID = newItem.unit;
            item.CurrencyID = newItem.currency;
            item.VAT = newItem.vatRate;
            item.Price1 = newItem.price;
            item.Discount = newItem.discount;
            item.DisPayment = newItem.disPayment;
            item.AllowEdit = newItem.allowEdit;
            item.ModifiedDate = DateTime.Now;

            return ItemUoW.EntityRepository<PriceTableItemRepository>()
                          .Update(item);

        }

        public bool RemovePriceItem(string primeId)
        {
            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);

            var priceTableItem = itemUoW
                   .EntityRepository<PriceTableItemRepository>()
                   .Find(item => item.Id.ToString() == primeId)
                   .FirstOrDefault();

            if (priceTableItem == null) return false;

            return itemUoW
                   .EntityRepository<PriceTableItemRepository>()
                   .Remove(priceTableItem);
        }

        //[INUSE] get price item => click them hang
        public ItemUiInfo GetItemForUIByProdId2(string prodId2, string priceId)
        {
            var productUoW = new UnitOfWork<E00T_Product>(UoW.context);
            var product = productUoW.EntityRepository<ProductRepository>()
                                    .Find(product => product.ProdID2 == prodId2)
                                    .FirstOrDefault();

            if (product == null) return null;

            var productUnitUoW = new UnitOfWork<E00T_ProductUnit>(UoW.context);
            var productUnit = productUnitUoW.EntityRepository<ProductUnitRepository>()
                                    .Find(productUnit => productUnit.ProdId.ToString() == product.Id.ToString())
                                    .FirstOrDefault();
            return new ItemUiInfo
            {
                primeId = Guid.NewGuid().ToString(),
                id = product.Id.ToString(),
                name = product.ProdName,
                unit = productUnit.UnitName,
                currency = "VND",
                vatRate = 0,
                price = 0,
                discount = 0,
                disPayment = 0,
                allowEdit = true,
                priceId = priceId,
                id2 = product.ProdID2
            };  
        }

        public bool UpdateOrAddPriceTableInfo(E00T_PriceTable_Info info)
        {
            try
            {
                var update = UoW.EntityRepository<PriceTableRepository>()
                            .Update(info);

                if (update != null) return true;

                var add = UoW.EntityRepository<PriceTableRepository>()
                            .Add(info);

                if (add == null) return false;
                return true;

            }
            catch (Exception ex)
            {
                var add = UoW.EntityRepository<PriceTableRepository>()
                            .Add(info);

                return true;
            }
        }

        public bool UpdateOrAddPriceTableItem(ItemUiInfo itemUi)
        {
            UnitOfWork<E00T_PriceTable_Item> itemUoW = new(UoW.context);

            var existing = itemUoW.EntityRepository<PriceTableItemRepository>()
                            .Find(item => item.Id.ToString() == itemUi.primeId)
                            .FirstOrDefault();

            if (existing != null)
            {
                //update
                //existing.PriceID = itemUi.priceId;
                //existing.ProdID = itemUi.id;
                existing.UnitID = itemUi.unit;
                existing.CurrencyID = itemUi.currency.ToUpper();
                existing.VAT = itemUi.vatRate;
                existing.Price1 = itemUi.price;
                existing.Price2 = itemUi.price;
                existing.Price3 = itemUi.price;
                existing.Discount = itemUi.discount;
                existing.DisPayment = itemUi.disPayment;
                existing.AllowEdit = itemUi.allowEdit;
                existing.ModifiedBy = 1;
                existing.ModifiedDate = DateTime.Now;

                var update = itemUoW.EntityRepository<PriceTableItemRepository>()
                                .Update(existing);

                if (update == null) return false;
                return true;
            }
            else
            {
                //add
                UnitOfWork<E00T_PriceTable_Item> itemUoW2 = new(UoW.context);
                var newItem = new E00T_PriceTable_Item()
                {
                    Id = Guid.Parse(itemUi.primeId),
                    PriceID = itemUi.priceId,
                    ProdID = itemUi.id,
                    UnitID = itemUi.unit,
                    CurrencyID = itemUi.currency.ToUpper(),
                    VAT = itemUi.vatRate,
                    Price1 = itemUi.price,
                    Price2 = itemUi.price,
                    Price3 = itemUi.price,
                    Discount = itemUi.discount,
                    DisPayment = itemUi.disPayment,
                    AllowEdit = itemUi.allowEdit,
                    ModifiedBy = 1,
                    ModifiedDate = DateTime.Now,
                    CreatedDate = DateTime.Now,
                    CreatedBy = 1,
                };

                var add = itemUoW2.EntityRepository<PriceTableItemRepository>()
                                .Add(newItem);

                if (add == null) return false;
                return true;
            }
            
        }

        public bool UpdateOrAddPriceTableItems(List<ItemUiInfo> items)
        {
            foreach(ItemUiInfo item in items)
            {
                if (!UpdateOrAddPriceTableItem(item)) return false;
            }

            return true;
        }
    }
}
