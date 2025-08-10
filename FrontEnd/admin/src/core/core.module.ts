import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FeaturesRoutingModule } from 'src/features/features-routing.module';
import { NavbarComponent } from './layouts/navbar/navbar.component';
import { MastheadComponent } from './layouts/masthead/masthead.component';
import { MainComponent } from './layouts/main/main.component';
import { UserOptionComponent } from './layouts/masthead/user-option/user-option.component';
import { FeaturesModule } from 'src/features/features.module';
import { SharedModule } from 'src/shared/shared.module';



@NgModule({
  declarations: [
    NavbarComponent,
    MastheadComponent,
    MainComponent,
    UserOptionComponent,
  ],
  imports: [
    CommonModule,
    FeaturesRoutingModule,
    FeaturesModule,
    SharedModule
  ],
  exports: [
    MastheadComponent,
    MainComponent,
    NavbarComponent
  ]
})
export class CoreModule { }
