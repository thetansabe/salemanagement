import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { FeaturesRoutingModule } from './features-routing.module';
import { BanHangThuModule } from './ban-hang-thu/ban-hang-thu.module';
import { BanHangThuComponent } from './ban-hang-thu/ban-hang-thu.component';
import { HangHoaVatTuModule } from './hang-hoa-vat-tu/hang-hoa-vat-tu.module';
import { BangGiaComponent } from './bang-gia/bang-gia.component';
import { ThemBangGiaComponent } from './bang-gia/them-bang-gia/them-bang-gia.component';
import { ChiTietBangComponent } from './bang-gia/chi-tiet-bang/chi-tiet-bang.component';
import { ThemSanPhamComponent } from './bang-gia/them-san-pham/them-san-pham.component';
import { FormsModule } from '@angular/forms';
import { SharedModule } from 'src/shared/shared.module';
import { ShowModalService } from 'src/core/services/show_modal/show-modal.service';
import { SuaBangGiaComponent } from './bang-gia/sua-bang-gia/sua-bang-gia.component';
import { HangHoaVatTuComponent } from './hang-hoa-vat-tu/hang-hoa-vat-tu.component';

@NgModule({
  declarations: [
    BangGiaComponent,
    ThemBangGiaComponent,
    ChiTietBangComponent,
    ThemSanPhamComponent,
    SuaBangGiaComponent,

    
  ],
  imports: [
    SharedModule,
    CommonModule,
    HttpClientModule,
    FeaturesRoutingModule,
    BanHangThuModule,
    HangHoaVatTuModule,
    FormsModule
  ],
  exports: [
    FeaturesRoutingModule,
    BanHangThuModule,
    HangHoaVatTuModule
  ],
  providers: [
    ShowModalService
  ],
  
  bootstrap: [BanHangThuComponent]
})
export class FeaturesModule { }
