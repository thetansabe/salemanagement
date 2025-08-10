import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { HangHoaVatTuRoutingModule } from './hang-hoa-vat-tu-routing.module';
import { HangHoaVatTuComponent } from './hang-hoa-vat-tu.component';
import { DanhSachHangHoaComponent } from './danh-sach-hang-hoa/danh-sach-hang-hoa.component';
import { SharedModule } from 'src/shared/shared.module';
import { ProductService } from './product.service';
import { KhaiHangHoaComponent } from './khai-hang-hoa/khai-hang-hoa.component';


@NgModule({
  providers: [
    ProductService
  ],
  declarations: [
    HangHoaVatTuComponent,
    DanhSachHangHoaComponent,
    KhaiHangHoaComponent,
  ],
  imports: [
    CommonModule,
    SharedModule,
    HangHoaVatTuRoutingModule,

  ],
  exports: [
    HangHoaVatTuComponent,
    DanhSachHangHoaComponent,
    KhaiHangHoaComponent,
  ]
})
export class HangHoaVatTuModule { }
