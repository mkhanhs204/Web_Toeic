import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { Header } from '../header/header';
import { Footer } from '../footer/footer';
import { Course } from '../../core/models/course.model';
import { Level } from '../../core/models/level.model';
import { CourseService } from '../../core/services/course.service';
import { LevelService } from '../../core/services/level.service';
import { AuthService } from '../../core/services/auth.service';

export interface RoadmapStageView {
  id?: number;
  tabLabel: string;
  badge: string;
  targetScore: number;
  title: string;
  description: string;
  durationHint: string;
  steps: { day: string; title: string; skill: string }[];
}

@Component({
  selector: 'app-homepage',
  imports: [Header, Footer, CommonModule, RouterModule],
  templateUrl: './homepage.html',
  styleUrl: './homepage.css',
})
export class Homepage implements OnInit {
  courses: Course[] = [];
  levels: Level[] = [];
  isLoadingCourses = true;
  selectedStageIndex = 0;

  private readonly defaultStages: RoadmapStageView[] = [
    {
      tabLabel: '0 → 450+',
      badge: 'Chặng 1 • Nền tảng',
      targetScore: 450,
      title: 'Xây gốc Ngữ pháp & Từ vựng TOEIC cốt lõi',
      description:
        'Làm quen cấu trúc đề thi TOEIC 7 Part, củng cố thì cơ bản, từ loại và phản xạ nghe Part 1–2.',
      durationHint: '4 tuần • ~25 phút/ngày',
      steps: [
        { day: 'Day 01', title: 'Từ loại & Cấu trúc câu cơ bản (Part 5)', skill: 'Grammar' },
        { day: 'Day 02', title: 'Tranh tả người & Vật thường gặp (Part 1)', skill: 'Listening' },
        { day: 'Day 03', title: '30 Từ vựng chủ đề Office & Flashcards', skill: 'Vocabulary' },
      ],
    },
    {
      tabLabel: '450 → 650+',
      badge: 'Chặng 2 • Tăng tốc',
      targetScore: 650,
      title: 'Bứt phá kỹ năng Nghe hội thoại & Đọc hiểu',
      description:
        'Làm chủ bẫy câu hỏi Wh-Questions, luyện đọc nhanh Part 6–7 và nâng vốn từ vựng công sở.',
      durationHint: '6 tuần • ~35 phút/ngày',
      steps: [
        { day: 'Day 12', title: 'Chiến thuật bắt Keyword Part 3 & Part 4', skill: 'Listening' },
        { day: 'Day 15', title: 'Mệnh đề quan hệ & Giới từ nâng cao', skill: 'Grammar' },
        { day: 'Day 18', title: 'Đọc hiểu Email & Thông báo (Part 7)', skill: 'Reading' },
      ],
    },
    {
      tabLabel: '650 → 850+',
      badge: 'Chặng 3 • Chuyên sâu',
      targetScore: 850,
      title: 'Luyện đề thực chiến Part 1–7 & Tối ưu tốc độ',
      description:
        'Giải trọn vẹn các cụm đa đoạn văn, phân tích Transcript chi tiết và luyện Checkpoint chuẩn 990.',
      durationHint: '6 tuần • ~45 phút/ngày',
      steps: [
        { day: 'Day 28', title: 'Suy luận ngữ cảnh & Ngụ ý người nói', skill: 'Listening' },
        { day: 'Day 31', title: 'Double & Triple Passages chuyên sâu', skill: 'Reading' },
        { day: 'Checkpoint', title: 'Thi thử TOEIC chấm điểm thang 990', skill: 'Full Test' },
      ],
    },
  ];

  roadmapStages: RoadmapStageView[] = [...this.defaultStages];

  constructor(
    private courseService: CourseService,
    private levelService: LevelService,
    public authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadCoursesAndLevels();
  }

  private loadCoursesAndLevels(): void {
    this.isLoadingCourses = true;
    this.courseService.getAll().subscribe({
      next: (res) => {
        this.courses = res || [];
        this.isLoadingCourses = false;
        const primaryCourseId = this.courses[0]?.id ?? 1;
        this.loadLevelsForCourse(primaryCourseId);
      },
      error: () => {
        this.isLoadingCourses = false;
        this.loadLevelsForCourse(1);
      },
    });
  }

  private loadLevelsForCourse(courseId: number): void {
    this.levelService.getByCourse(courseId).subscribe({
      next: (res) => {
        const activeLevels = (res || [])
          .filter((l) => l.is_Active)
          .sort((a, b) => a.sort_Order - b.sort_Order);

        this.levels = activeLevels;
        if (activeLevels.length > 0) {
          this.roadmapStages = activeLevels.slice(0, 3).map((lvl, index) => {
            const fallback = this.defaultStages[index] ?? this.defaultStages[0];
            const score = lvl.targetScore || fallback.targetScore;
            return {
              id: lvl.id,
              tabLabel:
                index === 0
                  ? `0 → ${score}+`
                  : `${activeLevels[index - 1]?.targetScore || fallback.targetScore - 200} → ${score}+`,
              badge: `Chặng ${index + 1} • Target ${score}+`,
              targetScore: score,
              title: lvl.title || fallback.title,
              description: lvl.description || fallback.description,
              durationHint: fallback.durationHint,
              steps: fallback.steps,
            };
          });
        }
      },
      error: () => {
        // Keep defaultStages gracefully for guests / offline preview
      },
    });
  }

  get primaryCourse(): Course | null {
    return this.courses.length > 0 ? this.courses[0] : null;
  }

  get primaryCourseId(): number {
    return this.primaryCourse?.id ?? 1;
  }

  get activeStage(): RoadmapStageView {
    return this.roadmapStages[this.selectedStageIndex] ?? this.roadmapStages[0];
  }

  get currentUser() {
    return this.authService.getCurrentUser();
  }

  selectStage(index: number): void {
    this.selectedStageIndex = index;
  }

  openCourse(id: number): void {
    this.router.navigate(['/users/viewcourse', id]);
  }

  startStage(levelId?: number): void {
    if (levelId) {
      this.router.navigate(['/users/lessonpage'], {
        queryParams: { levelId },
      });
      return;
    }
    this.router.navigate(['/users/viewcourse', this.primaryCourseId]);
  }

  goComingSoon(): void {
    this.router.navigate(['/commingsoon']);
  }
}
