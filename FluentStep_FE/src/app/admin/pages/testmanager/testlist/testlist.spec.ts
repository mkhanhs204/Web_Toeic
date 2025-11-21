import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Testlist } from './testlist';

describe('Testlist', () => {
  let component: Testlist;
  let fixture: ComponentFixture<Testlist>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Testlist]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Testlist);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
