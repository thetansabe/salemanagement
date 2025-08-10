using ERP.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP.E00T.Service;
using ERP.Base;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Xml;

namespace ERP.E00T.Api
{
    [ApiController]
    [Route("E00T_PriceTable_Info")]
    public class PriceTableController : BasicController<E00T_PriceTable_Info>, IPriceTableController
    {
        private readonly PriceTableService _priceTableService;

        public PriceTableController(IService<E00T_PriceTable_Info> iService)
            : base(iService)
        {
            _priceTableService = (PriceTableService)currentService;
        }

        //SetDefault_Price(ByVal PriceCode As String, ByVal ProdCat As String)
        public class PriceCode_ProdCat
        {
            public string PriceCode { get; set; }
            public string ProdCat { get; set; }
        }

        [HttpPut("SetDefault_Price")]
        public string SetDefault_Price([FromBody] PriceCode_ProdCat obj)
        {
            return _priceTableService.SetDefault_Price(obj.PriceCode, obj.ProdCat);
        }

        //GetOneItem_PriceTableList(ByVal Code As String, ByVal Name As String, ByVal FormDate As Date, ByVal ToDate As Date, ByVal Lang As String) As DataTable
        [HttpGet("GetOneItem_PriceTableList")]
        public E00T_PriceTable_Info GetOneItem_PriceTableList(
            [FromQuery] string priceId,
            [FromQuery] string priceName,
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate,
            [FromQuery] string lang)
        {
            return _priceTableService
                .GetOneItem_PriceTableList(priceId, priceName, fromDate, toDate, lang);
        }

        //Public Function CheckInvalid_PriceTable(ByVal PriceID As String, ByVal TuNgay As Date, ByVal DenNgay As Date, ByVal CustKind As String, ByVal NoUse As Boolean) As DataTable
        [HttpGet("CheckInvalid_PriceTable")]
        public IEnumerable<E00T_PriceTable_Info> CheckInvalid_PriceTable(
            [FromQuery] string priceId,
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate,
            [FromQuery] string custKind,
            [FromQuery] bool isNoUse)
        {
            return _priceTableService
                .CheckInvalid_PriceTable(priceId, fromDate, toDate, custKind, isNoUse);
        }

        //UpdateNoUse_PriceTable(ByVal PriceID As String)
        [HttpPut("UpdateNoUse_PriceTable")]
        public string UpdateNoUse_PriceTable([FromBody] string priceId)
        {
            return _priceTableService.UpdateNoUse_PriceTable(priceId);
        }

        //A_DelPrice(ByVal PriceID As String)
        [HttpDelete("DelPrice")]
        public string DelPrice([FromBody] string priceId)
        {
            return _priceTableService.A_DelPrice(priceId);
        }

        //A_GetDSHangHoa_ForCreate()
        [HttpGet("GetDSHangHoa_ForCreate")]
        public IEnumerable<HangHoa_ForCreate> A_GetDSHangHoa_ForCreate()
        {
            return _priceTableService.A_GetDSHangHoa_ForCreate();
        }

        //CHECKUNIT_INVALID(ByVal ProdID As String, ByVal UnitID As String)
        [HttpGet("CHECKUNIT_INVALID")]
        public bool Checkunit_Invalid([FromQuery] string prodId, [FromQuery] int unitId)
        {
            Guid prodIdGuid = Guid.Parse(prodId);
            return _priceTableService.Checkunit_Invalid(prodIdGuid, unitId);
        }

        //A_GetDSUnitOfProd(Optional ByVal ProdID As String = "")
        [HttpGet("GetDSUnitOfProd")]
        public IEnumerable<E00T_ProductUnit> GetDSUnitOfProd(string prodId)
        {
            return _priceTableService.A_GetDSUnitOfProd(prodId);
        }

        //GetOneItem_PriceTable(ByRef dtInfo As DataTable, ByRef dtItem As DataTable, ByVal ID As String)
        [HttpGet("GetOneItem_PriceTable")]
        public E00T_PriceTable_Info GetOneItem_PriceTable(string id)
        {
            return _priceTableService.GetOneItem_PriceTable(id);
        }

        // // // // // E00C_Price_Support.vb

        //A_GetPrice_ByProductID(ByVal ProdID As String, Optional ByVal lang As String = "v") As DataTable
        [HttpGet("GetPrice_ByProductID")]
        public IEnumerable<PriceItem_Info> GetPrice_ByProductID([FromQuery] string prodId, [FromQuery] string lang = "v")
        {
            return _priceTableService.GetPrice_ByProductID(prodId, lang);
        }


        //A_GetAllPrice_ProductID(ByVal ProdID As String, ByVal UnitID As String, Optional ByVal lang As String = "v") As DataTable
        [HttpGet("GetAllPrice_ProductID")]
        public IEnumerable<AllPriceItem_Info> GetAllPrice_ProductID([FromQuery] string prodId, [FromQuery] string unitId, [FromQuery] string lang = "v")
        {
            return _priceTableService.GetAllPrice_ProductID(prodId, unitId, lang);
        }

        //Public Function A_GetPrice_ByProductID_ByPriceCode(ByVal PriceID As String, ByVal ProdID As String, Optional ByVal lang As String = "v") As DataTable
        [HttpGet("GetPrice_ByProductID_ByPriceCode")]
        public IEnumerable<PriceItem_Info> GetPrice_ByProductID_ByPriceCode([FromQuery] string priceId, [FromQuery] string prodId, [FromQuery] string lang = "v")
        {
            return _priceTableService.GetPrice_ByProductID_ByPriceCode(priceId, prodId, lang);
        }

        //Public Sub A_GetPriceTable(ByVal PriceID As String, ByRef dtInfo As DataTable, ByVal dtItem As DataTable, Optional ByVal lang As String = "v")
        [HttpGet("GetPriceTable")]
        public IEnumerable<string> GetPriceTable([FromQuery] string priceId, [FromQuery] string lang = "v")
        {
            return _priceTableService.GetPriceTable(priceId, lang);
        }

        //Public Sub A_GetPriceTable(ByVal PriceID As String, ByVal NoUse As Integer, ByRef dtInfo As DataTable, ByVal dtItem As DataTable, Optional ByVal lang As String = "v")
        [HttpGet("GetPriceTable_NoUse_Info")]
        public IEnumerable<E00T_PriceTable_Info> GetPriceTable_NoUse_Info([FromQuery] string priceId, [FromQuery] bool noUse)
        {
            return _priceTableService.GetPriceTable_NoUse_Info(priceId, noUse);
        }

        [HttpGet("GetPriceTable_ProCat")]
        public IEnumerable<HangHoa_ForCreate> GetPriceTable_ProCat([FromQuery] string priceId, [FromQuery] string lang = "v")
        {
            return _priceTableService.GetPriceTable_ProCat(priceId, lang);
        }

        //A_CodeName_PriceTable(Optional ByVal lang As String = "v") As DataTable
        [HttpGet("CodeName_PriceTable")]
        public IEnumerable<PriceItem_Info> CodeName_PriceTable([FromQuery] string lang = "v")
        {
            return _priceTableService.CodeName_PriceTable(lang);
        }

        //Public Sub GetPriceDefault(ByRef PriceDefault As Decimal, ByRef AllowEdit As Boolean, ByVal ProdID As String, ByVal UnitID As String)
        [HttpGet("GetPriceDefault")]
        public PriceItem_Info GetPriceDefault([FromQuery] string prodId, [FromQuery] string unitId)
        {
            return _priceTableService.GetPriceDefault(prodId, unitId);
        }

        //Public Sub GetPriceDefault_New(ByVal ProdID As String, ByVal UnitID As String, ByRef PriceDefault As Decimal, ByRef AllowEdit As Boolean)
        [HttpGet("GetPriceDefault_New")]
        public PriceItem_Info GetPriceDefault_New([FromQuery] string prodId, [FromQuery] string unitId)
        {
            return _priceTableService.GetPriceDefault_New(prodId, unitId);
        }

        //public PriceTable_GetPrice
        //and PriceTable_GetPrice_ByCurrency
        [HttpGet("PriceTable_GetPrice")]
        public PriceItem_Info PriceTable_GetPrice([FromQuery] string prodId, [FromQuery] string unitId, [FromQuery] string custId, [FromQuery] string currency = "VND")
        {
            return _priceTableService.PriceTable_GetPrice(prodId, unitId, custId, currency);
        }

        //Public Function PriceTable_GetPriceDefault() As String
        [HttpGet("PriceTable_GetPriceDefault")]
        public string PriceTable_GetPriceDefault()
        {
            return _priceTableService.PriceTable_GetPriceDefault();
        }


        [HttpPost("AddInfo")]
        public IActionResult Add_PriceTable([FromBody] InfoForAdd model)
        {
            try
            {
                var res = _priceTableService.Add_PriceTable(
                    model.id,
                    model.priceName,
                    model.priceNameE,
                    model.priceNameO,
                    model.prodCat,
                    DateTime.Parse(model.fromDate),
                    DateTime.Parse(model.toDate),
                    model.def,
                    model.noUse,
                    model.priceDefault,
                    model.allowEdit,
                    model.vat,
                    model.applyCustKind
                );

                if (res != null)
                {
                    return new OkObjectResult(new { success = true, message = "Success! New price table info added" });
                }

                return new OkObjectResult(new { success = false, message = "Failed! Undefined" });
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new { success = false, message = "Failed! " + ex }); ;
            }
        }

        //Add new price table item

        [HttpPost("PTItem_additem")]
        public IActionResult AddItem([FromBody] ItemForAdd model)
        {
            try
            {
                var res = _priceTableService.Add_Item(
                    model.PriceId,
                    model.ProdId,
                    model.UnitId,
                    model.CurrencyId,
                    model.Vat,
                    model.Price1,
                    model.Price2,
                    model.Price3,
                    model.Discount,
                    model.DisPayment,
                    model.AllowEdit
                );

                if (res != null) return new OkObjectResult(new { success = true, message = "Success! New price table info added" });
                return new OkObjectResult(new { success = false, message = "Failed! Item existed" });

            }catch(Exception ex)
            {
                return new BadRequestObjectResult(new { success = false, message = "Failed! " + ex });
            }
        }

        [HttpGet("GetPTItem_ByPriceId")]
        public IEnumerable<E00T_PriceTable_Item> GetAllItemByPriceId([FromQuery] string priceId)
        {
            return _priceTableService.GetAllItemByPriceId(priceId);
        }

        [HttpGet("GetItemForUI_ByProdId")]
        public IEnumerable<ItemUiInfo> GetItemForUI([FromQuery] string prodId)
        {
            return _priceTableService.GetItemForUi(prodId);
        }

        [HttpGet("GetItemsForUI_ByPriceId")]
        public IEnumerable<ItemUiInfo> GetItemForUiByPriceId([FromQuery] string priceId)
        {
            return _priceTableService.GetItemForUiByPriceId(priceId);
        }

        [HttpPut("UpdatePriceTableInfo")]
        public IActionResult UpdatePriceInfo([FromBody] InfoForAdd model)
        {
            try {
                if (_priceTableService.UpdatePriceInfo(model) != null)
                {
                    return new OkObjectResult(new { success = true, message = "Success! updated at id: " + model.id });
                }

                return new OkObjectResult(new { success = false, message = "Failed! May be wrong price id" });
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new { success = false, message = "Failed! " + ex });
            }
        }

        [HttpPut("UpdatePriceTableItem")]
        public IActionResult UpdatePriceItem([FromBody] ItemUiInfo model)
        {
            try
            {
                if (_priceTableService.UpdatePriceItem(model) != null)
                {
                    return new OkObjectResult(new { success = true, message = "Success! updated at prime id: " + model.primeId });
                }

                return new OkObjectResult(new { success = false, message = "Failed! May be wrong prime id" });
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new { success = false, message = "Failed! " + ex });
            }
        }

        [HttpDelete("RemoveItemRow")]
        public IActionResult RemovePriceItem([FromBody] string primeId)
        {
            try
            {
                if (_priceTableService.RemovePriceItem(primeId))
                {
                    return new OkObjectResult(new { success = true, message = "Success! Remove item prime id: " + primeId });
                }

                return new OkObjectResult(new { success = false, message = "Failed! May be wrong prime id" });

            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new { success = false, message = "Failed! " + ex });
            }
        }

        [HttpGet("GetDefaultItemForUIByProdId2")]
        public ItemUiInfo GetItemForUIByProdId2([FromQuery] string prodId2, [FromQuery] string priceId)
        {
            return _priceTableService.GetItemForUIByProdId2(prodId2, priceId);
        }

        [HttpPost("UpdateOrAddPriceTableInfo")]
        public IActionResult UpdateOrAddPriceTableInfo([FromBody] E00T_PriceTable_Info info)
        {
            try
            {
                if (_priceTableService.UpdateOrAddPriceTableInfo(info))
                {
                    return new OkObjectResult(new { success = true, message = "Success! Saved table: " + info.Id });
                }

                return new OkObjectResult(new { success = false, message = "Failed! Something went wrong" });

            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new { success = false, message = "Failed! " + ex });
            }
        }

        [HttpPost("UpdateOrAddPriceTableItem")]
        public IActionResult UpdateOrAddPriceTableItem([FromBody] List<ItemUiInfo> items)
        {
            try
            {
                if (_priceTableService.UpdateOrAddPriceTableItems(items))
                {
                    return new OkObjectResult(new { success = true, message = "Success! Saved new items " });
                }

                return new OkObjectResult(new { success = false, message = "Failed! Something went wrong" });

            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new { success = false, message = "Failed! " + ex });
            }
        }
    }
}
