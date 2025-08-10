export const environment = {
    production: false,
    //Docker
    //apiBaseUrl: 'http://localhost:8082', 

    //Dev env
    apiBaseUrl: 'http://localhost:5280',
    apiGetItemForCreate: '/E00T_PriceTable_Info/GetDSHangHoa_ForCreate',
    apiGetAddedItems: '/E00T_PriceTable_Info/GetItemForUI_ByProdId',
    apiAddPriceTableInfo: '/E00T_PriceTable_Info/AddInfo',
    apiAddPriceTableItem: '/E00T_PriceTable_Info/PTItem_additem',
    apiGetPriceTableInfo: '/E00T_PriceTable_Info/GetAll',
    apiGetPriceTableInfoById: '/E00T_PriceTable_Info/GetOneItem_PriceTable',
    apiGetPriceTableItemsByPriceId: '/E00T_PriceTable_Info/GetItemsForUI_ByPriceId',
    apiGetItemForUiByProdId2: '/E00T_PriceTable_Info/GetDefaultItemForUIByProdId2',
    apiSavePriceTableInfo: '/E00T_PriceTable_Info/UpdateOrAddPriceTableInfo',
    apiSavePriceTableItem: '/E00T_PriceTable_Info/UpdateOrAddPriceTableItem',
    apiAddProductWInfo: '/Product/Add',
    apiGetAllProductWInfo: '/Product/GetAllCustom',
    apiDeleteProductWInfo: '/Product/DeleteOneCustom',
    apiUpdateProductWInfo: '/Product/UpdateOneCustom',
}