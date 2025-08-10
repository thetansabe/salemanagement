import { Component, OnInit } from '@angular/core';
import { ProductInfo } from 'src/shared/modal/product-info.modal';
import { ProductService } from '../product.service';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'sc-khai-hang-hoa',
  templateUrl: './khai-hang-hoa.component.html',
  styleUrls: ['./khai-hang-hoa.component.scss']
})
export class KhaiHangHoaComponent implements OnInit {

  constructor(private productService: ProductService,
              private routerForce: Router, 
              private route: ActivatedRoute) { }

  //#region Properties, Bindings
  Units: string[] = [];
  ProductNameModal: string = "";
  UnitNameModal: string = "";
  //#endregion
  
  //#region Life Cycles
  ngOnInit(): void {
    this.Units = ["Cái", "Chiếc", "Lít", "Cm", "Bao", "Chai", "Bình", "Thùng", "Túi", "Kg"];
  }
  //#endregion

  onSubmit() {
    this.productService.addNewProduct(this.ProductNameModal, this.UnitNameModal).subscribe(
      (data: ProductInfo) => {
        console.log(data);
        this.routerForce.navigate(['/hang-hoa-vat-tu/danh-sach-hang-hoa'])
      }
    );
  }

  onClose() {
    const parentRoute = this.route.parent;
    if (parentRoute) {
      this.routerForce.navigate([parentRoute.routeConfig?.path]);
    }
    this.routerForce.navigate(['/hang-hoa-vat-tu'])
  }

  Log() {
    console.log(this.ProductNameModal);
    console.log(this.UnitNameModal);
  }

}




