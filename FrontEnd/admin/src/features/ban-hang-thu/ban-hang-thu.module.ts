import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BanHangThuComponent } from './ban-hang-thu.component';
import { HoaDonBanHangComponent } from './hoa-don-ban-hang/hoa-don-ban-hang.component';
import { PhieuThuCongNoComponent } from './phieu-thu-cong-no/phieu-thu-cong-no.component';
import { RouterModule } from '@angular/router';
import { BanHangThuRoutingModule } from './ban-hang-thu-routing.module';



@NgModule({
  declarations: [
    BanHangThuComponent,
    HoaDonBanHangComponent,
    PhieuThuCongNoComponent,
  ],
  imports: [
    CommonModule,
    BanHangThuRoutingModule
  ],
  exports: [
    BanHangThuComponent,
    HoaDonBanHangComponent,
    PhieuThuCongNoComponent,
    BanHangThuRoutingModule
  ]
})
export class BanHangThuModule { }
