import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class SwitchDarkService {
  isOn = false;
  
  switchDark(){
    this.isOn = !this.isOn;
    console.log(this.isOn);
    
  }
}