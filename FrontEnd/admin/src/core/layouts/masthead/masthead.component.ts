import { Component, OnInit } from '@angular/core';
import { ToggleAccountOptionsService } from 'src/core/services/toggle_account_options/toggle-account-options.service';

@Component({
  selector: 'sc-masthead',
  templateUrl: './masthead.component.html',
  styleUrls: ['./masthead.component.scss']
})
export class MastheadComponent implements OnInit {

  constructor(public ToggleOption : ToggleAccountOptionsService) { }

  ngOnInit(): void {
  }

}
