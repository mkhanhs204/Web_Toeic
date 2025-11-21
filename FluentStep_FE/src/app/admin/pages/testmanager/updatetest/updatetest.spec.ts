import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Updatetest } from './updatetest';

describe('Updatetest', () => {
  let component: Updatetest;
  let fixture: ComponentFixture<Updatetest>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Updatetest]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Updatetest);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
