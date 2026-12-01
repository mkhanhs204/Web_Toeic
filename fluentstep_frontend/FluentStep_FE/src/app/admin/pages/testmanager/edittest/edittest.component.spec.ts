import { ComponentFixture, TestBed } from '@angular/core/testing';
import { EditTestComponent } from './edittest.component';

describe('EditTestComponent', () => {
  let component: EditTestComponent;
  let fixture: ComponentFixture<EditTestComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditTestComponent],   // standalone component
    }).compileComponents();

    fixture = TestBed.createComponent(EditTestComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
