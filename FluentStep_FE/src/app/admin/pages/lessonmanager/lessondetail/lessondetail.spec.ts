import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Lessondetail } from './lessondetail';

describe('Lessondetail', () => {
  let component: Lessondetail;
  let fixture: ComponentFixture<Lessondetail>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Lessondetail]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Lessondetail);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
