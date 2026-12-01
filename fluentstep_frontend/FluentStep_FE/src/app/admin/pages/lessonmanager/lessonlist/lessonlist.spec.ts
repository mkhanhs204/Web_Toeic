import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Lessonlist } from './lessonlist';

describe('Lessonlist', () => {
  let component: Lessonlist;
  let fixture: ComponentFixture<Lessonlist>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Lessonlist]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Lessonlist);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
