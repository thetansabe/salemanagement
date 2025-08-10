import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { CoreModule } from 'src/core/core.module';
import { FeaturesModule } from 'src/features/features.module';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { BanHangThuModule } from 'src/features/ban-hang-thu/ban-hang-thu.module';
import { BanHangThuRoutingModule } from 'src/features/ban-hang-thu/ban-hang-thu-routing.module';
import { SharedModule } from 'src/shared/shared.module';

@NgModule({
  declarations: [
    AppComponent,
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    CoreModule,  
    FeaturesModule,
    SharedModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
