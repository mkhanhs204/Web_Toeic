import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Testdetail } from './testdetail';

describe('Testdetail', () => {
  let component: Testdetail;
  let fixture: ComponentFixture<Testdetail>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Testdetail]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Testdetail);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
