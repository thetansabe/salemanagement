import { HttpClient } from '@angular/common/http';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { Observable } from 'rxjs';
import { ItemForCreate } from '../bang-gia.interfaces';
import { environment as devEnv } from 'src/environments/environment';

@Component({
  selector: 'sc-them-san-pham',
  templateUrl: './them-san-pham.component.html',
  styleUrls: ['./them-san-pham.component.scss'],
})

export class ThemSanPhamComponent {
  @Output() getSelectedItemsFunc = new EventEmitter<string[]>();

  constructor(private http: HttpClient) {}

  url = devEnv.apiBaseUrl + devEnv.apiGetItemForCreate;

  itemsForCreate$?: Observable<ItemForCreate[]>;

  ngOnInit() {
    this.itemsForCreate$ = this.http.get<ItemForCreate[]>(
      this.url
    );

    // this.itemsForCreate$.subscribe((item) => {
    //   console.log("them-san-pham-render: ",item);
    // });
  }

  addedItemIds : string[] = [];
  addItemForCreate(item : string){
    if(this.addedItemIds.includes(item)){
      this.addedItemIds = this.addedItemIds.filter(addedItem => addedItem !== item);
      return;
    }

    this.addedItemIds.push(item);
  }

  public getAddedItems(): void{
    this.getSelectedItemsFunc.emit(this.addedItemIds);
  }
}
