import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ViewdetailsTestComponent } from './viewtestdetail.component';

describe('ViewdetailsTestComponent', () => {
  let component: ViewdetailsTestComponent;
  let fixture: ComponentFixture<ViewdetailsTestComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ViewdetailsTestComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ViewdetailsTestComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
