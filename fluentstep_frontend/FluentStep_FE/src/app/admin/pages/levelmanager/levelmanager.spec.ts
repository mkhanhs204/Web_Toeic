import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Levelmanager } from './levelmanager';

describe('Levelmanager', () => {
  let component: Levelmanager;
  let fixture: ComponentFixture<Levelmanager>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Levelmanager]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Levelmanager);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
