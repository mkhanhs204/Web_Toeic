
import { Component, OnInit, OnDestroy } from '@angular/core';
import { Header } from '../header/header';
import { Footer } from '../footer/footer';
import { Course } from '../../core/models/course.model';
import { CourseService } from '../../core/services/course.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
@Component({
  selector: 'app-homepage',
  imports: [Header, Footer,CommonModule],
  templateUrl: './homepage.html',
  styleUrl: './homepage.css',
})
export class Homepage implements OnInit, OnDestroy {
  courses: Course[] = [];
  
  // Slideshow properties - Load images from assets/images folder
  slideshowImages: string[] = [
    '/assets/images/leader.png',
    '/assets/images/OIP.jpg',
    '/assets/images/OIP.webp'
    
  ];
  currentSlideIndex: number = 0;
  private slideInterval: any;

  constructor(
    private courseService: CourseService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.getCourses();
    this.startSlideshow();
  }

  ngOnDestroy(): void {
    this.stopSlideshow();
  }

  startSlideshow(): void {
    this.slideInterval = setInterval(() => {
      this.nextSlide();
    }, 3000); // Change slide every 3 seconds
  }

  stopSlideshow(): void {
    if (this.slideInterval) {
      clearInterval(this.slideInterval);
    }
  }

  nextSlide(): void {
    this.currentSlideIndex = (this.currentSlideIndex + 1) % this.slideshowImages.length;
  }

  previousSlide(): void {
    this.currentSlideIndex = (this.currentSlideIndex - 1 + this.slideshowImages.length) % this.slideshowImages.length;
  }

  goToSlide(index: number): void {
    this.currentSlideIndex = index;
    // Restart slideshow timer when manually changing slide
    this.stopSlideshow();
    this.startSlideshow();
  }

  getCourses() {
    this.courseService.getAll().subscribe({
      next: (res) => {
        this.courses = res;
      },
      error: (err) => {
        console.error('Error loading courses:', err);
      }
    });
  }

  openCourse(id: number) {
    this.router.navigate(['/users/viewcourse', id]);
  }
  goComingSoon() {
  this.router.navigate(['/commingsoon']);
  }
}
