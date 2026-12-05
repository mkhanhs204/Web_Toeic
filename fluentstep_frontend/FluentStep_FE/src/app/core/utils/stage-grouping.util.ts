export interface LevelLike {
  id?: number;
  title: string;
  description?: string;
  difficulty?: number;
  targetScore?: number;
  sort_Order?: number;
}

export type ModuleTrack = 'grammar' | 'vocab' | 'listening' | 'reading' | 'general';

export interface ModuleDisplay<T extends LevelLike = LevelLike> {
  level: T;
  shortTitle: string;
  track: ModuleTrack;
  trackLabel: string;
  badgeClass: string;
  icon: string;
}

export interface StageGroup<T extends LevelLike = LevelLike> {
  key: string;
  stageNumber: number;
  badge: string;
  title: string;
  subtitle: string;
  durationDays: number;
  audience: string;
  outcomes: string[];
  studyGuide: string[];
  targetScore: number;
  difficulty: number;
  modules: ModuleDisplay<T>[];
}

export function classifyModuleTrack(title: string): {
  track: ModuleTrack;
  trackLabel: string;
  badgeClass: string;
  icon: string;
} {
  const t = (title || '').toLowerCase();
  if (t.includes('từ vựng') || t.includes('vocab')) {
    return {
      track: 'vocab',
      trackLabel: 'Từ vựng',
      badgeClass: 'bg-indigo-50 text-indigo-700 border-indigo-200',
      icon: 'style'
    };
  }
  if (t.includes('nghe') || t.includes('listening')) {
    return {
      track: 'listening',
      trackLabel: 'Listening',
      badgeClass: 'bg-sky-50 text-sky-700 border-sky-200',
      icon: 'headphones'
    };
  }
  if (t.includes('ngữ pháp') || t.includes('grammar')) {
    const isReading = t.includes('reading') || t.includes('đọc');
    return {
      track: isReading ? 'reading' : 'grammar',
      trackLabel: isReading ? 'Ngữ pháp & Reading' : 'Ngữ pháp',
      badgeClass: isReading
        ? 'bg-emerald-50 text-emerald-700 border-emerald-200'
        : 'bg-amber-50 text-amber-700 border-amber-200',
      icon: 'menu_book'
    };
  }
  if (t.includes('reading') || t.includes('đọc')) {
    return {
      track: 'reading',
      trackLabel: 'Reading',
      badgeClass: 'bg-emerald-50 text-emerald-700 border-emerald-200',
      icon: 'article'
    };
  }
  return {
    track: 'general',
    trackLabel: 'Học phần',
    badgeClass: 'bg-slate-100 text-slate-700 border-slate-200',
    icon: 'folder'
  };
}

export function stripStagePrefix(title: string): string {
  const cleaned = (title || '').replace(/^Chặng\s*\d+\s*[•\-:|–—]\s*/i, '').trim();
  return cleaned || title;
}

export function groupLevelsIntoStages<T extends LevelLike>(levels: T[]): StageGroup<T>[] {
  const sorted = [...(levels || [])].sort(
    (a, b) => (a.sort_Order ?? 0) - (b.sort_Order ?? 0) || (a.id ?? 0) - (b.id ?? 0)
  );

  const stageMap = new Map<string, StageGroup<T>>();

  for (const lv of sorted) {
    const diff = lv.difficulty || 1;
    const score = lv.targetScore || 0;

    const prefixMatch = (lv.title || '').match(/^Chặng\s*(\d+)/i);
    let stageNum = prefixMatch ? Number(prefixMatch[1]) : 0;

    if (!stageNum) {
      if (score >= 750 || diff >= 3) stageNum = 3;
      else if (score >= 500 || diff === 2) stageNum = 2;
      else stageNum = 1;
    }

    const key = `stage-${stageNum}`;
    if (!stageMap.has(key)) {
      const meta = getStageMeta(stageNum, score, diff);
      stageMap.set(key, {
        key,
        stageNumber: stageNum,
        badge: meta.badge,
        title: meta.title,
        subtitle: meta.subtitle,
        durationDays: meta.durationDays,
        audience: meta.audience,
        outcomes: meta.outcomes,
        studyGuide: meta.studyGuide,
        targetScore: meta.targetScore,
        difficulty: meta.difficulty,
        modules: []
      });
    }

    const trackInfo = classifyModuleTrack(lv.title);
    stageMap.get(key)!.modules.push({
      level: lv,
      shortTitle: stripStagePrefix(lv.title),
      ...trackInfo
    });
  }

  return Array.from(stageMap.values()).sort((a, b) => a.stageNumber - b.stageNumber);
}

function getStageMeta(stageNum: number, score: number, diff: number) {
  if (stageNum === 1) {
    return {
      badge: 'Chặng 1',
      title: 'Nền tảng TOEIC (0 – 300+)',
      subtitle: 'Xây vững gốc Ngữ pháp cốt lõi và 25 chủ đề Từ vựng thông dụng trước khi bước vào luyện đề.',
      durationDays: 35,
      audience: 'Người mới bắt đầu, mất gốc ngữ pháp hoặc mục tiêu lấy nền chắc 300–400+.',
      outcomes: [
        'Nắm chắc 6 từ loại trọng tâm (Danh, Động, Đại, Tính, Trạng, Giới từ) và 4 thì nền tảng.',
        'Sở hữu vốn từ vựng cơ bản phủ 25 chủ đề giao tiếp & văn phòng quen thuộc.',
        'Đọc hiểu cấu trúc câu đơn chuẩn xác để sẵn sàng bước vào Part 5–6.'
      ],
      studyGuide: [
        'Tuần 1–2 (Ngày 1–14): Hoàn thành trọn 7 bài Ngữ pháp Plus và làm đủ 4 Mini Test kiểm tra từng chuyên đề.',
        'Tuần 3–5 (Ngày 16–34): Học lần lượt 8 cụm Từ vựng Cơ bản, kết hợp Flashcard & nghe audio lặp lại mỗi ngày.',
        'Cuối chặng (Ngày 35): Làm bài Final Test Nền tảng để chốt lỗ hổng trước khi lên Chặng 2.'
      ],
      targetScore: score || 300,
      difficulty: 1
    };
  }
  if (stageNum === 2) {
    return {
      badge: 'Chặng 2',
      title: 'Trung cấp TOEIC (300 – 600+)',
      subtitle: 'Tăng tốc đồng đều cả 3 mảng: Ngữ pháp & Reading Part 5–7, Từ vựng công sở và Listening Part 1–4.',
      durationDays: 49,
      audience: 'Học viên đã có nền tảng 300+, cần đạt chuẩn đầu ra 550 – 650+ phục vụ tốt nghiệp/đi làm.',
      outcomes: [
        'Xử lý nhanh các dạng ngữ pháp trọng điểm Part 5–6 (Hòa hợp S-V, Bị động, Liên từ, Mệnh đề quan hệ).',
        'Làm chủ kỹ năng nghe Part 1–2 và bắt ý chính hội thoại/bài nói ngắn Part 3–4.',
        'Nắm chắc 10 chủ đề từ vựng kinh doanh cốt lõi (Hợp đồng, Nhân sự, Hóa đơn, Vận chuyển…).'
      ],
      studyGuide: [
        'Học xen kẽ 3 học phần theo Lịch theo tuần (Reading → Từ vựng → Listening) để tránh nhàm chán và tăng phản xạ.',
        'Sau mỗi 5 chủ đề Từ vựng, làm ngay Mini Test 1 & 2; giữa chặng (Ngày 24) làm cặp Progress Test Listening + Reading.',
        'Cuối chặng (Ngày 42–49): Tổng ôn Part 7 Scanning và chinh phục Final Test 300–600+.'
      ],
      targetScore: score || 600,
      difficulty: 2
    };
  }
  if (stageNum === 3) {
    return {
      badge: 'Chặng 3',
      title: 'Chuyên sâu TOEIC (600 – 800+)',
      subtitle: 'Hóa giải các bẫy kinh điển Part 1–4, nâng cấp Paraphrasing Part 7 và chữa đề thực chiến toàn diện.',
      durationDays: 60,
      audience: 'Học viên đã đạt ~550–600+, mục tiêu bứt phá 750 – 850+ với tốc độ và độ chính xác cao.',
      outcomes: [
        'Làm chủ điểm ngữ pháp nâng cao (Mệnh đề quan hệ rút gọn, Thể giả định, Vị trí trạng từ).',
        'Nhận diện và né trọn 4 bẫy Part 2, 3 bẫy Part 3 và bẫy thông tin nhiễu Part 4.',
        'Thành thạo kỹ thuật Paraphrasing, Skimming & Scanning nâng cao cho đoạn đơn/đôi/ba Part 7.'
      ],
      studyGuide: [
        'Duy trì đều 45–60 phút/ngày: kết hợp 1 bài kỹ thuật Reading/Listening với 1 chủ đề Từ vựng Chuyên sâu.',
        'Hoàn thành đủ 3 Mini Test + Kiểm tra Giữa kỳ (Ngày 27) để rà tốc độ làm bài dưới áp lực thời gian.',
        'Giai đoạn nước rút: Xem kỹ chuỗi Chữa đề thực chiến Lesson 27 và thi thử Full Test 800+.'
      ],
      targetScore: score || 800,
      difficulty: 3
    };
  }
  return {
    badge: `Chặng ${stageNum}`,
    title: `Chặng ${stageNum} (Mục tiêu ${score || diff * 300}+)`,
    subtitle: 'Các học phần chuyên biệt được sắp xếp theo trình tự khoa học.',
    durationDays: 30,
    audience: 'Học viên đang theo học lộ trình chuẩn hóa trên FluentStep.',
    outcomes: [
      'Nắm vững kiến thức trọng tâm của từng học phần.',
      'Hoàn thành bài kiểm tra đánh giá cuối chặng.'
    ],
    studyGuide: [
      'Học lần lượt theo từng học phần hoặc theo thứ tự ngày được gợi ý.',
      'Hoàn thành video, tài liệu PDF và bài kiểm tra để củng cố kiến thức.'
    ],
    targetScore: score || diff * 300,
    difficulty: diff || stageNum
  };
}
