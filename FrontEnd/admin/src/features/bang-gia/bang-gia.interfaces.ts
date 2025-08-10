export interface PriceTableItem {
  priceId: string;
  prodId: string;
  vat: number;
  price1: number;
  price2: number;
  price3: number;
  discount: number;
  disPayment: number;
  unitId: string;
  allowEdit: boolean;
  currencyId: string;
}

export interface ItemUiInfo {
  id: string; //prodId _ input
  name: string; //prodName _ ItemForCreate
  unit: string; //unitName _ ItemForCreate
  currency: string; //currencyId _ PriceTableItem
  vatRate: number; //vat _ PriceTableItem
  price: number; //price1 _ PriceTableItem
  discount: number; //discount _ PriceTableItem
  disPayment: number; //disPayment _ PriceTableItem
  allowEdit: boolean; //allowEdit _ PriceTableItem
  primeId?: string; //Id _ PriceTableItem
  priceId?: string; //priceId _ PriceTableItem
  id2: string; //prodId2 _ Product
}

export interface PriceTableInfo {
  id: string;
  priceName: string;
  priceNameE: string;
  priceNameO: string;
  prodCat: string;
  fromDate: string;
  toDate: string;
  def: boolean;
  noUse: boolean;
  priceDefault: string;
  allowEdit: boolean;
  vat: boolean;
  applyCustKind: string;
}

export interface ItemForCreate {
  prodID: string;
  prodName: string;
  prodCatName: string;
  unitID: number,
  unitName: string;
}

export interface ApiResponse{
  success: boolean;
  message: string;
}

