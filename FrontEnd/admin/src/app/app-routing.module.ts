import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MainComponent } from 'src/core/layouts/main/main.component';
import { BangGiaComponent } from 'src/features/bang-gia/bang-gia.component';

const routes: Routes = [
  { path: '', component: MainComponent },
  
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
