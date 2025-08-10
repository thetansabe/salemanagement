import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { environment as devEnv } from 'src/environments/environment';
import { ShowModalService } from 'src/core/services/show_modal/show-modal.service';
import { PriceTableInfo } from './bang-gia.interfaces';
import { Observable } from 'rxjs';

@Component({
  selector: 'sc-bang-gia',
  templateUrl: './bang-gia.component.html',
  styleUrls: ['./bang-gia.component.scss']
})

export class BangGiaComponent{

  constructor(
    public modalService: ShowModalService,
    private http: HttpClient
  ){}

  url = devEnv.apiBaseUrl + devEnv.apiGetPriceTableInfo;

  priceTableInfos$?: Observable<PriceTableInfo[]>;

  ngOnInit(){
    this.priceTableInfos$ = this.http.get<PriceTableInfo[]>(
      this.url
    );

    // this.priceTableInfos$.subscribe((item) => {
    //   console.log("render PT infos: ",item);
    // });
  }
}
