
import { NgModule } from '@angular/core';
import { Routes, RouterModule, Router } from '@angular/router';
import { HoaDonBanHangComponent } from './hoa-don-ban-hang/hoa-don-ban-hang.component';
import { PhieuThuCongNoComponent } from './phieu-thu-cong-no/phieu-thu-cong-no.component';

const banhangthuroutes: Routes = [
    { path: 'ban-hang-thu/hoa-don-ban-hang', component: HoaDonBanHangComponent},
    { path: 'ban-hang-thu/phieu-thu-cong-no', component: PhieuThuCongNoComponent}

 ];

@NgModule({
  imports: [
    RouterModule.forChild(banhangthuroutes),
],
  exports: [RouterModule],
  //bootstrap: [BanHangThuComponent]
  
})
export class BanHangThuRoutingModule { }