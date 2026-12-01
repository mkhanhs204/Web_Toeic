import { ComponentFixture, TestBed } from '@angular/core/testing';
<<<<<<< HEAD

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
=======
import { AddtestComponent } from './addtest';
import { RouterTestingModule } from '@angular/router/testing';
import { Router } from '@angular/router';
import { By } from '@angular/platform-browser';

describe('AddtestComponent', () => {
  let component: AddtestComponent;
  let fixture: ComponentFixture<AddtestComponent>;
  let router: Router;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [AddtestComponent],
      imports: [RouterTestingModule]
    }).compileComponents();

    fixture = TestBed.createComponent(AddtestComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
>>>>>>> origin/NguyenTienHop
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
<<<<<<< HEAD
=======

  it('should navigate to add-lesson when Add for Lesson button is clicked', () => {
    const navigateSpy = spyOn(router, 'navigate');
    const button = fixture.debugElement.query(By.css('.btn-primary')).nativeElement;
    button.click();
    expect(navigateSpy).toHaveBeenCalledWith(['/add-lesson']);
  });

  it('should navigate to add-level when Add for Level button is clicked', () => {
    const navigateSpy = spyOn(router, 'navigate');
    const button = fixture.debugElement.query(By.css('.btn-secondary')).nativeElement;
    button.click();
    expect(navigateSpy).toHaveBeenCalledWith(['/add-level']);
  });
>>>>>>> origin/NguyenTienHop
});
