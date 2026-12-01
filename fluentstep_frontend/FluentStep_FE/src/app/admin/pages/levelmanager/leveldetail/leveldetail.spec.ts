import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Leveldetail } from './leveldetail';

describe('Leveldetail', () => {
  let component: Leveldetail;
  let fixture: ComponentFixture<Leveldetail>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Leveldetail]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Leveldetail);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
