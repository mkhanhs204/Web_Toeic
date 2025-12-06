import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Lessonpage } from './lessonpage';

describe('Lessonpage', () => {
  let component: Lessonpage;
  let fixture: ComponentFixture<Lessonpage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Lessonpage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Lessonpage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
