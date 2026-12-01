// src/app/admin/pages/testmanager/manage-tests/manage-tests.component.ts
import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { forkJoin } from 'rxjs';

import { TestService } from '../../../../core/services/test.service';
import { TestDto } from '../../../../core/models/test.model';
import { LevelService } from '../../../../core/services/level.service';
import { Level } from '../../../../core/models/level.model';

@Component({
  standalone: true,
  selector: 'test-manage-tests',
  templateUrl: './testlist.html',
  styleUrls: ['./testlist.css'],
  imports: [CommonModule],
})
export class Testlist implements OnInit {
  deleteMessage: string | null = null;
  tests: TestDto[] = [];

  // map levelId -> courseId
  courseByLevel: Record<number, number> = {};

  constructor(
    private router: Router,
    private testService: TestService,
    private levelService: LevelService
  ) {}

  ngOnInit(): void {
    this.loadTests();
  }

  loadTests(): void {
    this.testService.getAll().subscribe({
      next: (data) => {
        this.tests = data;
        this.loadCoursesForLevels();
      },
      error: (err) => {
        console.error('Error loading tests', err);
        alert('Error loading tests');
      },
    });
  }

  private loadCoursesForLevels(): void {
    // lấy các level_Id khác null
    const levelIds = Array.from(
      new Set(
        this.tests
          .map((t) => t.level_Id)
          .filter((id): id is number => id !== null && id !== undefined)
      )
    );

    if (levelIds.length === 0) return;

    const requests = levelIds.map((id) => this.levelService.getById(id));

    forkJoin(requests).subscribe({
      next: (levels: Level[]) => {
        levels.forEach((lv) => {
          if(lv.id==null) return;
          this.courseByLevel[lv.id] = (lv as any).course_Id;
        });
      },
      error: (err) => {
        console.error('Error loading levels for tests', err);
      },
    });
  }

  getCourseId(test: TestDto): string | number {
    if (test.level_Id == null) return '-';
    const cid = this.courseByLevel[test.level_Id];
    return cid !== undefined ? cid : '...';
  }

  onEdit(test: TestDto) {
    this.router.navigate([`/admin/testmanager/edittest`, test.id]);
  }

  onDelete(test: TestDto) {
    const ok = confirm('Are you sure you want to delete this test?');
    if (!ok) return;

    this.testService.delete(test.id).subscribe({
      next: () => {
        this.tests = this.tests.filter((t) => t.id !== test.id);
        this.deleteMessage = 'Test deleted successfully.';
        setTimeout(() => {
          this.deleteMessage = null;
        }, 2000);
      },
      error: (err) => {
        console.error('Error deleting test', err);
        alert('Failed to delete the test');
      },
    });
  }
}
