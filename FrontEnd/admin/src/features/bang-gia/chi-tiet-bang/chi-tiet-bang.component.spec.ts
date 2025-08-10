import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ChiTietBangComponent } from './chi-tiet-bang.component';

describe('ChiTietBangComponent', () => {
  let component: ChiTietBangComponent;
  let fixture: ComponentFixture<ChiTietBangComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ChiTietBangComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ChiTietBangComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
