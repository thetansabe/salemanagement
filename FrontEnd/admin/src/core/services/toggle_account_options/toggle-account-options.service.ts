import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ToggleAccountOptionsService {
  isAccountOptionShow = false;
  
  showAccountOptions(){
    this.isAccountOptionShow = !this.isAccountOptionShow;
  }
}