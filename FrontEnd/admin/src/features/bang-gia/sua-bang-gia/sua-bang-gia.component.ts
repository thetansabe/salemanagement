import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { environment as devEnv } from 'src/environments/environment';
import { ItemUiInfo, PriceTableInfo, PriceTableItem } from '../bang-gia.interfaces';
import { Observable, concatMap, from, map, mergeAll } from 'rxjs';

@Component({
  selector: 'sc-sua-bang-gia',
  templateUrl: './sua-bang-gia.component.html',
  styleUrls: ['./sua-bang-gia.component.scss']
})

export class SuaBangGiaComponent {
  
  currPriceId !: string;

  constructor(private http: HttpClient, private route: ActivatedRoute) { 
    this.route.params.subscribe(params => {
      this.currPriceId = params['priceId'];
    });
  };

  

  async savePriceTable(data: {
    info: PriceTableInfo;
    items: ItemUiInfo[];
  }) {
    console.log("info: ", data.info);
    console.log("items: ", data.items);
  }

}
