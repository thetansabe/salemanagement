import { TestBed } from '@angular/core/testing';

import { ShowMenyService } from './show-meny.service';

describe('ShowMenyService', () => {
  let service: ShowMenyService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ShowMenyService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
