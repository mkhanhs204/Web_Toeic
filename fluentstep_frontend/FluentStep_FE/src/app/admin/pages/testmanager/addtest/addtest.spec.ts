import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { AddtestComponent } from './addtest';

describe('AddtestComponent', () => {
  let component: AddtestComponent;
  let fixture: ComponentFixture<AddtestComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddtestComponent],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(AddtestComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
