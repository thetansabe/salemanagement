import { Component } from '@angular/core';
import { SwitchDarkService } from 'src/core/services/switch_dark/switch-dark.service';

@Component({
  selector: 'components-user-option',
  templateUrl: './user-option.component.html',
  styleUrls: ['./user-option.component.scss']
})

export class UserOptionComponent {
  constructor(public switchDark: SwitchDarkService){}
}
