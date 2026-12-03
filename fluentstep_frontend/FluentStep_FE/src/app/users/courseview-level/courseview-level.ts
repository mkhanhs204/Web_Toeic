import { Component, OnInit } from '@angular/core';
import { Level } from '../../core/models/level.model';
import { LevelService } from '../../core/services/level.service';
import { Footer } from '../../components/footer/footer';
import { Header } from '../../components/header/header';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-courseview-level',
  imports: [Header, Footer, CommonModule],
  templateUrl: './courseview-level.html',
  styleUrl: './courseview-level.css',
})
export class CourseviewLevel implements OnInit {
  levels: Level[] = [];
  isLoading = true;

  constructor(
    private levelService: LevelService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadLevels();
  }

  loadLevels() {
    this.levelService.getAll().subscribe({
      next: (data) => {
        this.levels = data
          .filter((l) => l.is_Active)
          .sort((a, b) => a.sort_Order - b.sort_Order);
        this.isLoading = false;
      },
      error: (err) => {
        console.error(err);
        this.isLoading = false;
      },
    });
  }

  goLessonPage(levelId?: number) {
    if (levelId) {
      this.router.navigate(['/users/lessonpage'], {
        queryParams: { levelId: levelId },
      });
    } else {
      this.router.navigate(['/users/lessonpage']);
    }
  }
}
