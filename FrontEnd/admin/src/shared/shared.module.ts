import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ContainerComponent } from './components/container/container.component';
import { HttpClientModule } from '@angular/common/http';
import { ProductService } from 'src/features/hang-hoa-vat-tu/product.service';
import { FormsModule } from '@angular/forms';
import { BasicModalComponent } from './basic-modal/basic-modal.component';
import { NotificationBoxComponent } from './components/notification-box/notification-box.component';

@NgModule({
  declarations: [
    ContainerComponent, 
    BasicModalComponent,
    NotificationBoxComponent
  ],
  imports: [
    CommonModule, 
    HttpClientModule, 
    FormsModule
  ],
  exports: [
    ContainerComponent,
    HttpClientModule,
    FormsModule,
    BasicModalComponent,
    NotificationBoxComponent
  ],
})
export class SharedModule {}
