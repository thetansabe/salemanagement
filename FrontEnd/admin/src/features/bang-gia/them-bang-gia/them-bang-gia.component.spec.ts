import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ThemBangGiaComponent } from './them-bang-gia.component';

describe('ThemBangGiaComponent', () => {
  let component: ThemBangGiaComponent;
  let fixture: ComponentFixture<ThemBangGiaComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ThemBangGiaComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ThemBangGiaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
