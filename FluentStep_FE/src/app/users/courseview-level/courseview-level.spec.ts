import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CourseviewLevel } from './courseview-level';

describe('CourseviewLevel', () => {
  let component: CourseviewLevel;
  let fixture: ComponentFixture<CourseviewLevel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CourseviewLevel]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CourseviewLevel);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
