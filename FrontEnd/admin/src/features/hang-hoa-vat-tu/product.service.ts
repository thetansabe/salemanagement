import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment as devEnv } from 'src/environments/environment';
import { Observable } from 'rxjs';
import { ProductInfo } from 'src/shared/modal/product-info.modal';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  constructor(private http: HttpClient) { }


  getProductWInfo() : Observable<ProductInfo[]> {
    return this.http.get<ProductInfo[]>(devEnv.apiBaseUrl + devEnv.apiGetAllProductWInfo)
  }

  addNewProduct(productName: string, unitName: string): Observable<ProductInfo> {
    return this.http.post<ProductInfo>(devEnv.apiBaseUrl + devEnv.apiAddProductWInfo + '?productName=' + productName + '&unitName='+ unitName,null)  
  }

  editProduct(productToEdit: ProductInfo): Observable<ProductInfo> {
    // const httpOptions = {
    //   headers: new HttpHeaders({ 'Content-Type': 'application/json' })
    // };
    return this.http.put<ProductInfo>(devEnv.apiBaseUrl + devEnv.apiUpdateProductWInfo,productToEdit);
  }

  deleteProduct(productId: string): Observable<ProductInfo> {
    return this.http.delete<ProductInfo>(devEnv.apiBaseUrl + devEnv.apiDeleteProductWInfo + '?productId=' + productId)
  }
}
