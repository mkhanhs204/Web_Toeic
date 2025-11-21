import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Addtest } from './addtest';

describe('Addtest', () => {
  let component: Addtest;
  let fixture: ComponentFixture<Addtest>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Addtest]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Addtest);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
