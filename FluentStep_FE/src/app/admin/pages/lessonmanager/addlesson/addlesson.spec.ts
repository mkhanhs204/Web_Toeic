import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Addlesson } from './addlesson';

describe('Addlesson', () => {
  let component: Addlesson;
  let fixture: ComponentFixture<Addlesson>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Addlesson]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Addlesson);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
