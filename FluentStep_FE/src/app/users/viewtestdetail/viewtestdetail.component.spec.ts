import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ViewtestdetailComponent } from './viewtestdetail.component';

describe('ViewtestdetailComponent', () => {
  let component: ViewtestdetailComponent;
  let fixture: ComponentFixture<ViewtestdetailComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ViewtestdetailComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ViewtestdetailComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
