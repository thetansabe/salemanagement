import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SuaBangGiaComponent } from './sua-bang-gia.component';

describe('SuaBangGiaComponent', () => {
  let component: SuaBangGiaComponent;
  let fixture: ComponentFixture<SuaBangGiaComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SuaBangGiaComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SuaBangGiaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
