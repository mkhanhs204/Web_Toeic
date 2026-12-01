import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Commingsoon } from './commingsoon';

describe('Commingsoon', () => {
  let component: Commingsoon;
  let fixture: ComponentFixture<Commingsoon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Commingsoon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Commingsoon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
