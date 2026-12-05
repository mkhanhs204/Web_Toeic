import { Component } from '@angular/core';
import { StatsService } from '../../../core/services/stats.service';
import { DashboardStats } from '../../../core/models/DashboardStats.model';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class AdminDashboard {
stats: DashboardStats = {
    totalCourses: 0,
    totalLessons: 0,
    totalUsers: 0,
    totalTest: 0
  };

  loading = false;
  errorMessage = '';

  constructor(private statsService: StatsService) {}

  ngOnInit(): void {
    this.loadStats();
  }

  loadStats(): void {
    this.loading = true;
    this.statsService.getDashboardStats().subscribe({
      next: (res) => {
        this.stats = res;
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Failed to load dashboard stats';
        this.loading = false;
      }
    });
  }
}
