import { Component, OnInit } from '@angular/core';
import { SwitchDarkService } from 'src/core/services/switch_dark/switch-dark.service';

@Component({
  selector: 'sc-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent  implements OnInit{
  public get switchDark(): SwitchDarkService {
    return this._switchDark;
  }
  public set switchDark(value: SwitchDarkService) {
    this._switchDark = value;
  }

  title = 'SaleManagement-UI';

  intervalSub : any;

  ngOnInit(){
    this.intervalSub = setInterval(() => {
      console.log("Hello from ngOnInit");
      
    }, 1000);
  }

  ngOnDestroy(){
    if(this.intervalSub){
      clearInterval(this.intervalSub);
    }
  }

  constructor(private _switchDark: SwitchDarkService){}
}
