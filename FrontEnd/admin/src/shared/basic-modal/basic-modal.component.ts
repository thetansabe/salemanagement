import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'sc-basic-modal',
  templateUrl: './basic-modal.component.html',
  styleUrls: ['./basic-modal.component.scss']
})

export class BasicModalComponent {
  @Input() showModal?: boolean;
  @Output() toggleModal: EventEmitter<void> = new EventEmitter<void>();

  onCloseModal() {
    this.toggleModal.emit();
  }
}
