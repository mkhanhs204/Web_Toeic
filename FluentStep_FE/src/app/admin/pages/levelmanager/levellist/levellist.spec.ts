import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Levellist } from './levellist';

describe('Levellist', () => {
  let component: Levellist;
  let fixture: ComponentFixture<Levellist>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Levellist]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Levellist);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
