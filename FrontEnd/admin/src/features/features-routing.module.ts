import { NgModule } from '@angular/core';
import { Routes, RouterModule, Router } from '@angular/router';
import { BanHangThuComponent } from './ban-hang-thu/ban-hang-thu.component';
import { HangHoaVatTuComponent } from './hang-hoa-vat-tu/hang-hoa-vat-tu.component';
import { DanhSachHangHoaComponent } from './hang-hoa-vat-tu/danh-sach-hang-hoa/danh-sach-hang-hoa.component';
import { KhaiHangHoaComponent } from './hang-hoa-vat-tu/khai-hang-hoa/khai-hang-hoa.component';
import { OutletContext } from '@angular/router';
import { BangGiaComponent } from './bang-gia/bang-gia.component';
import { ThemBangGiaComponent } from './bang-gia/them-bang-gia/them-bang-gia.component';
import { SuaBangGiaComponent } from './bang-gia/sua-bang-gia/sua-bang-gia.component';

const routes: Routes = [
  { path: 'ban-hang-thu', component: BanHangThuComponent },
  {
    path: 'hang-hoa-vat-tu',
    component: HangHoaVatTuComponent,
    children: [
      { path: 'danh-sach-hang-hoa', component: DanhSachHangHoaComponent },
      { path: 'khai-hang-hoa', component: KhaiHangHoaComponent },
    ],
  },
  { path: 'ban-hang-thu', component: BanHangThuComponent },
  {
    path: 'bang-gia',
    component: BangGiaComponent,
    children: [],
  },
  { path: 'them-bang-gia', component: ThemBangGiaComponent },
  { path: 'sua-bang-gia/:priceId', component: SuaBangGiaComponent },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
  //bootstrap: [BanHangThuComponent]
})
export class FeaturesRoutingModule {}
