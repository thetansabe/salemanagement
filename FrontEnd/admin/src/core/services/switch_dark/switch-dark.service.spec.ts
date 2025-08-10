import { TestBed } from '@angular/core/testing';

import { SwitchDarkService } from './switch-dark.service';

describe('SwitchDarkService', () => {
  let service: SwitchDarkService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SwitchDarkService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
