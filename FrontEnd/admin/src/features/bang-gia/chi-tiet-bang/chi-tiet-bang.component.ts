import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';
import { ApiResponse, ItemUiInfo, PriceTableInfo, PriceTableItem } from '../bang-gia.interfaces';
import { CurrencyPipe } from '@angular/common';
import { Observable, of, forkJoin } from 'rxjs';
import { v4 as uuidv4 } from 'uuid';
import { ShowModalService } from 'src/core/services/show_modal/show-modal.service';
import { environment as devEnv } from 'src/environments/environment';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'sc-chi-tiet-bang',
  templateUrl: './chi-tiet-bang.component.html',
  styleUrls: ['./chi-tiet-bang.component.scss'],
  providers: [CurrencyPipe]
})
export class ChiTietBangComponent {
  @Input() currPriceId !: string;
  @Input() isEditing!: boolean;

  // @Input() itemsForCreate !: ItemUiInfo[];
  @Output() savePriceTableFunc = 
    new EventEmitter<{ info: PriceTableInfo, items: ItemUiInfo[] } >();
  // @Input() infoForEdit !: PriceTableInfo;

  defaultPriceTableInfo: PriceTableInfo = {
    id: uuidv4(),
    priceName: "",
    priceNameE: "a",
    priceNameO: "a",
    prodCat: "Cat1",
    fromDate: "",
    toDate: "",
    def: true,
    noUse: false,
    priceDefault: "1",
    allowEdit: true,
    vat: true,
    applyCustKind: "Tất cả"
  };

  // GET price table info by id
  getPriceTableInfoByIdUrl = devEnv.apiBaseUrl + devEnv.apiGetPriceTableInfoById;
  priceTableInfo: PriceTableInfo = this.defaultPriceTableInfo

  // Get price table items by price id
  getPriceTableItemsByPriceIdUrl = devEnv.apiBaseUrl + devEnv.apiGetPriceTableItemsByPriceId;
  itemsForUI: ItemUiInfo[] = [];

  constructor(private http: HttpClient, public modalService: ShowModalService) {}

  ngOnInit() {
    if(this.isEditing){
      this.http.get<PriceTableInfo>(
        this.getPriceTableInfoByIdUrl + "?id=" + this.currPriceId
      ).subscribe(data => 
        this.priceTableInfo = data
      );
    }
    
    this.http.get<ItemUiInfo[]>(
      this.getPriceTableItemsByPriceIdUrl + "?priceId=" + this.currPriceId
    ).subscribe(data => this.itemsForUI = data);
    
  }

  inUseOptions: boolean[] = [true, false];
  currencyOptions: string[] = ['VND', 'USD', 'EUR'];
  vatOptions: number[] = [0, 5, 10];
  editOptions: boolean[] = [true, false];
  
  // Add new item for ui by ProdId2
  prodId2ForAdd !: string;
  getItemForUiByProdId2Url = devEnv.apiBaseUrl + devEnv.apiGetItemForUiByProdId2;
  
  addNewItemForUI(): void{
    this.http.get<ItemUiInfo>(
      this.getItemForUiByProdId2Url + "?prodId2=" + this.prodId2ForAdd + "&priceId=" + this.priceTableInfo.id
    ).subscribe(data => this.itemsForUI = [...this.itemsForUI, data])
  }

  // Save price table: update/add price table info then update/add price table items
  savePriceTableInfoUrl = devEnv.apiBaseUrl + devEnv.apiSavePriceTableInfo;
  savePriceTableItemUrl = devEnv.apiBaseUrl + devEnv.apiSavePriceTableItem; 
  savePriceTable(): void {
    console.log("info: ", this.priceTableInfo);
    console.log("items: ", this.itemsForUI);
    
    this.http.post(this.savePriceTableInfoUrl, this.priceTableInfo)
    .subscribe({
      next: data => {
        const res = data as ApiResponse;
        if(res.success){
          this.http.post(this.savePriceTableItemUrl, this.itemsForUI)
          .subscribe({
            error: e => console.log(e),
            complete: () => {}
          })
          
        }else{
          //toast failed message
          console.log(res);
        }
      },
      error: e => console.log(e),
      complete: console.log
    });
       
  }

  deleteItemRow(primeId?: string): void {
    this.modalService.toggleModal();
    this.itemsForUI = this.itemsForUI.filter(item => item.primeId !== primeId);
  }
}
