import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { ProductService } from 'src/features/hang-hoa-vat-tu/product.service';
import { ProductInfo } from 'src/shared/modal/product-info.modal';

@Component({
  selector: 'sc-danh-sach-hang-hoa',
  templateUrl: './danh-sach-hang-hoa.component.html',
  styleUrls: ['./danh-sach-hang-hoa.component.scss']
})

export class DanhSachHangHoaComponent implements OnInit {

  constructor(private productService: ProductService) { }

  //States
  products: ProductInfo[] = []
  units: string[] = []
  toDisplay: boolean = false;
  toDelete: boolean = false;
  ProductFocused: ProductInfo = {
    productId: "",
    productId2: "",
    productName: "",
    unitId: 0,
    unitName: "",
    partnerCode: "",
    partnerName: "",
    catCode: "",
    catName: ""
  }
  products$ : Observable<ProductInfo[]> = new Observable<ProductInfo[]>();
  
  //#region Life Cycle Hooks
  ngOnInit(): void {
      this.getAllProductWInfo()
      this.toDisplay = false;
      this.toDelete = false;
      this.units = ["Cái", "Chiếc", "Lít", "Cm", "Bao", "Chai", "Bình", "Thùng", "Túi", "Kg"];
  }
  //#endregion

  //#region Methods
  getAllProductWInfo(): void {
    this.products$ = this.productService.getProductWInfo()
    this.products$.subscribe({
      next: (data) => {
        console.log('All:', data)
        this.products = data
      }
    })
  }

  onEdit(p: ProductInfo) {
    this.toDisplay = true;
    this.toDelete = false;
    this.ProductFocused = p
    console.log(this.products)
  }
  onDelete(p: ProductInfo) {
    this.toDisplay = false;
    this.toDelete = true;
    this.ProductFocused = p
  }
  onDeleteConfirm() {
    this.ProductFocused.catCode = ""
    this.ProductFocused.partnerCode = ""
    this.productService.deleteProduct(this.ProductFocused.productId).subscribe(
      (data) => {
        console.log("Delete:",data);
        this.products$.subscribe(
          (data) => {
            console.log('How products changed:', this.products)
            this.products = data
          }
        )
        this.onClose()
      }
    );
  }
  onEditConfirm() {
    console.log("Before edit:", this.ProductFocused)
    this.productService.editProduct(this.ProductFocused).subscribe(
      (data) => {
        console.log(data);
        this.onClose()
      }
    );
  }
  onClose() {
    this.toDisplay = false;
    this.toDelete = false;
    this.ProductFocused = {
      productId: "",
      productId2: "",
      productName: "",
      unitId: 0,
      unitName: "",
      partnerCode: "",
      partnerName: "",
      catCode: "",
      catName: ""
    }

  }
  //#endregion
}
