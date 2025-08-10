import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { Observable, forkJoin, from, throwError } from 'rxjs';
import { environment as devEnv } from 'src/environments/environment';
import {
  ApiResponse,
  ItemUiInfo,
  PriceTableInfo,
  PriceTableItem,
} from '../bang-gia.interfaces';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import {
  mergeMap,
  map,
  mergeAll,
  toArray,
  concatAll,
  concatMap,
  catchError,
} from 'rxjs/operators';

@Component({
  selector: 'sc-them-bang-gia',
  templateUrl: './them-bang-gia.component.html',
  styleUrls: ['./them-bang-gia.component.scss'],
})
export class ThemBangGiaComponent {
  constructor(private http: HttpClient) {}

  getAddedItemIdsUrl = devEnv.apiBaseUrl + devEnv.apiGetAddedItems;
  savePriceTableInfoUrl = devEnv.apiBaseUrl + devEnv.apiAddPriceTableInfo;
  savePriceTableItemUrl = devEnv.apiBaseUrl + devEnv.apiAddPriceTableItem;

  itemsForUI$: Observable<ItemUiInfo[]> = new Observable<ItemUiInfo[]>();

  getSelectedItems(addedItemIds: string[]): void {
    this.itemsForUI$ = from(addedItemIds).pipe(
      concatMap((id) =>
        this.http.get<ItemUiInfo[]>(`${this.getAddedItemIdsUrl}?prodId=${id}`)
      ),
      mergeAll(),
      toArray()
    );

    // this.itemsForUI$.subscribe((items: ItemUiInfo[]) => {
    //   console.log('Items for UI:', items);
    // });
  }

  async savePriceTable(data: {
    info: PriceTableInfo;
    items: Observable<ItemUiInfo[]>;
  }) {
    // add price table info
    let newTableInfo = data.info;
    console.log('newTableInfo: ', newTableInfo);

    // add price table items
    const newTableItems = await data.items.toPromise();
    console.log('newTableItems: ', newTableItems);

    try {
      const response = await this.http
        .post(this.savePriceTableInfoUrl, newTableInfo, {
          headers: new HttpHeaders({
            'Content-Type': 'application/json',
          }),
        })
        .toPromise();

      if (response) {
        const res: ApiResponse = response as ApiResponse;
        if (res.success) {
          console.log(res.message);
          await this.savePriceTableItems(
            newTableItems as ItemUiInfo[],
            newTableInfo.id,
            this.savePriceTableItemUrl
          );
          window.location.reload();
        }
      }
    } catch (error) {
      console.log('Error adding price table info:', error);
      return;
    }
  }

  async savePriceTableItems(items: ItemUiInfo[], priceId: string, url: string) {
    const promise = from(items).pipe(
      map((item: ItemUiInfo) => {
        let priceTableItem: PriceTableItem = {
          priceId: priceId,
          prodId: item.id,
          vat: item.vatRate,
          price1: item.price,
          price2: item.price,
          price3: item.price,
          discount: item.discount,
          disPayment: item.disPayment,
          unitId: item.unit,
          allowEdit: item.allowEdit,
          currencyId: item.currency,
        };

        return priceTableItem;
      }),
      concatMap((priceTableItem: PriceTableItem) => {
        return this.http
          .post<ApiResponse>(url, priceTableItem, {
            headers: new HttpHeaders({
              'Content-Type': 'application/json',
            }),
          })
          .pipe(catchError((err) => throwError(err)));
      })
    ).toPromise()

    return await promise;
  }
}
