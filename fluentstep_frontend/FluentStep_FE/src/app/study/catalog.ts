export type Program = 'toeic' | 'ielts';
export type Skill = 'Listening' | 'Reading' | 'Writing' | 'Speaking';

export interface Lesson {
  id: string;
  title: string;
  goal: string;
  content?: string;
  example: string;
  minutes: number;
  practice: string;
}

export interface Chapter {
  id: string;
  title: string;
  lessons: Lesson[];
  test: string;
}

export interface Course {
  id: Program;
  name: string;
  target: string;
  description: string;
  outcomes?: string[];
  skills: Skill[];
  chapters: Chapter[];
}

export interface Question {
  id: string;
  skill: Skill;
  prompt: string;
  material: string;
  options: string[];
  correct?: number;
  explanation: string;
  lesson: string;
  topic: string;
}

export interface TestDefinition {
  id: string;
  program: Program;
  title: string;
  type: 'Theo dạng bài' | 'Thi thử';
  minutes: number;
  questions: Question[];
}

const where: Question = {
  id: 'location',
  skill: 'Listening',
  topic: 'Part 2 · Địa điểm',
  lesson: 'where',
  prompt: 'Which response best answers the question?',
  material: 'Where will the team meeting take place?',
  options: ['At half past nine.', 'In the conference room.', 'The marketing team.'],
  correct: 1,
  explanation: 'Where hỏi địa điểm. “In the conference room” chỉ nơi chốn, còn “at half past nine” chỉ thời gian.'
};

const when: Question = {
  id: 'time',
  skill: 'Listening',
  topic: 'Part 2 · Thời gian',
  lesson: 'when',
  prompt: 'Choose the most appropriate response.',
  material: 'When does the morning train leave?',
  options: ['From platform two.', 'A return ticket.', 'Just before eight.'],
  correct: 2,
  explanation: 'When cần một mốc thời gian. “Just before eight” nghĩa là ngay trước tám giờ.'
};

const indirect: Question = {
  id: 'indirect-resp',
  skill: 'Listening',
  topic: 'Part 2 · Câu trả lời gián tiếp',
  lesson: 'indirect',
  prompt: 'Select the most natural indirect response.',
  material: 'Where did you put the quarterly budget folder?',
  options: ['Ask Minh—he borrowed it ten minutes ago.', 'Every quarter in March.', 'Yes, it was under budget.'],
  correct: 0,
  explanation: 'Trong Part 2, đáp án đúng thường trả lời gián tiếp bằng cách chỉ người đang giữ đồ (“Ask Minh—he borrowed it ten minutes ago”).'
};

const notice: Question = {
  id: 'notice',
  skill: 'Reading',
  topic: 'Part 7 · Thông báo',
  lesson: 'notice',
  prompt: 'Where can visitors collect their badges?',
  material:
    'VISITOR NOTICE — BUILDING A\n\n' +
    'Starting this Wednesday, the main front desk in the lobby will be temporarily closed for electrical upgrades and lighting repairs.\n\n' +
    'All guests and delivery staff should collect their visitor badges at the security office beside the east entrance before taking the elevator.\n\n' +
    'Employees with permanent access cards may continue entering through the north corridor as usual. The main reception will reopen on Monday at 8:00 A.M.',
  options: ['At the main reception.', 'At the security office.', 'In the repair workshop.'],
  correct: 1,
  explanation: 'Đoạn thứ hai nêu rõ khách nhận thẻ tại “the security office beside the east entrance”.'
};

const library: Question = {
  id: 'library',
  skill: 'Listening',
  topic: 'Listening · Chi tiết',
  lesson: 'details',
  prompt: 'What should students bring to their first workshop?',
  material: 'Welcome to the library workshop. We will provide notebooks, so just bring your student card to sign in.',
  options: ['A notebook', 'A library book', 'A student card'],
  correct: 2,
  explanation: 'Người nói nhấn mạnh “just bring your student card”. Sổ ghi chép đã được cung cấp sẵn.'
};

const city: Question = {
  id: 'city',
  skill: 'Reading',
  topic: 'Reading · Ý chính',
  lesson: 'main-idea',
  prompt: 'Which heading best fits the paragraph?',
  material:
    'A cooler neighbourhood\n\n' +
    'Street trees provide continuous shade for pedestrians and measurably lower surface temperatures around commercial buildings.\n\n' +
    'In several neighbourhoods surveyed over three summers, planting native shade trees also reduced air-conditioning demand and made walking to work noticeably more comfortable during peak afternoon heat.',
  options: ['How trees improve urban comfort', 'The cost of summer travel', 'Why cities need taller buildings'],
  correct: 0,
  explanation: 'Cả bóng râm, giảm nhiệt độ, tiết kiệm điều hòa và trải nghiệm đi bộ đều minh họa lợi ích của cây xanh đô thị.'
};

const essay: Question = {
  id: 'essay',
  skill: 'Writing',
  topic: 'Writing · Task 2',
  lesson: 'topic-sentence',
  prompt: 'Write a body paragraph (80–120 words) supporting your view. Start with a clear topic sentence.',
  material: 'Some people believe cities should invest more in public parks rather than shopping centres. To what extent do you agree or disagree?',
  options: [],
  explanation: 'Tự đối chiếu theo tiêu chí Task Response & Coherence: câu đầu có nêu rõ luận điểm chính? Các câu sau có lý do, ví dụ cụ thể và liên kết mạch lạc với câu chủ đề?'
};

const talk: Question = {
  id: 'talk',
  skill: 'Speaking',
  topic: 'Speaking · Part 2',
  lesson: 'long-turn',
  prompt: 'Describe a place where you enjoy studying.',
  material: 'You should say:\n• Where it is\n• When you usually go there\n• What you study there\n• And explain why you enjoy studying in that place.',
  options: [],
  explanation: 'Nghe lại bản ghi và tự đối chiếu: bạn đã trả lời đủ 4 gợi ý trên cue card, phát âm rõ từ khóa và dùng từ nối tự nhiên chưa?'
};

export const listeningClips = new Map([
  [where.material, '/assets/study-audio/team-meeting.wav'],
  [when.material, '/assets/study-audio/morning-train.wav'],
  [library.material, '/assets/study-audio/library-workshop.wav']
]);

export const tests: TestDefinition[] = [
  { id: 't-part2', program: 'toeic', title: 'Hỏi và đáp trong công việc (Part 2)', type: 'Theo dạng bài', minutes: 4, questions: [where, when, indirect] },
  { id: 't-part7', program: 'toeic', title: 'Đọc thông báo nơi làm việc (Part 7)', type: 'Theo dạng bài', minutes: 4, questions: [notice] },
  { id: 't-mock', program: 'toeic', title: 'Thi thử TOEIC rút gọn', type: 'Thi thử', minutes: 8, questions: [where, when, indirect, notice] },
  { id: 'i-listen', program: 'ielts', title: 'Nghe chi tiết trong hội thoại', type: 'Theo dạng bài', minutes: 3, questions: [library] },
  { id: 'i-read', program: 'ielts', title: 'Tìm ý chính của đoạn văn', type: 'Theo dạng bài', minutes: 4, questions: [city] },
  { id: 'i-write', program: 'ielts', title: 'Phát triển đoạn lập luận Task 2', type: 'Theo dạng bài', minutes: 10, questions: [essay] },
  { id: 'i-speak', program: 'ielts', title: 'Miêu tả một địa điểm (Part 2)', type: 'Theo dạng bài', minutes: 4, questions: [talk] },
  { id: 'i-mock', program: 'ielts', title: 'Thi thử IELTS Academic rút gọn', type: 'Thi thử', minutes: 20, questions: [library, city, essay, talk] }
];

function lesson(
  q: Question,
  title: string,
  goal: string,
  content: string,
  example: string,
  practice: string,
  minutes: number
): Lesson {
  return { id: q.lesson, title, goal, content, example, minutes, practice };
}

export const courses: Course[] = [
  {
    id: 'toeic',
    name: 'TOEIC 650 · Nghe và đọc trong công việc',
    target: 'TOEIC 650',
    skills: ['Listening', 'Reading'],
    description: 'Luyện nghe hội thoại và đọc hiểu các thông báo, email quen thuộc trong môi trường công sở.',
    outcomes: [
      'Nhận diện nhanh từ để hỏi (Where, When, Who) và bẫy câu trả lời gián tiếp ở Part 2.',
      'Đọc lướt tìm từ khóa và đối chiếu bằng chứng trong thông báo công việc ở Part 7.',
      'Chữa lỗi sai theo từng dạng bài và quay lại đúng bài học liên quan.'
    ],
    chapters: [
      {
        id: 'responses',
        title: 'Nghe và phản hồi câu hỏi ngắn',
        test: 't-part2',
        lessons: [
          lesson(
            where,
            'Nhận diện câu hỏi Where',
            'Nghe từ để hỏi ở đầu câu, sau đó chọn phản hồi chỉ địa điểm và loại bẫy thời gian.',
            'Khi nghe từ để hỏi Where, tập trung vào giới từ chỉ nơi chốn (in, at, beside, next to, on the second floor) và loại ngay các đáp án chỉ giờ giấc hoặc Yes/No.',
            'Where is the new office? — Along the river, next to the station.',
            't-part2',
            12
          ),
          lesson(
            when,
            'Phân biệt When và Where',
            'Nhận biết câu hỏi về mốc thời gian và tránh nhầm lẫn âm gần giống với Where.',
            'Câu hỏi When thường đi cùng giới từ thời gian (at, on, before, by, in two hours). Luôn nghe kỹ 2 từ đầu tiên của câu hỏi trước khi phân tích 3 phương án.',
            'When is the next interview? — On Friday morning, right before ten.',
            't-part2',
            10
          ),
          lesson(
            indirect,
            'Nhận ra câu trả lời gián tiếp',
            'Chọn được phản hồi tự nhiên khi người nói không trả lời trực tiếp địa điểm hay thời gian.',
            'Ở mức điểm TOEIC 650+, nhiều câu Part 2 dùng câu trả lời gián tiếp như “Ask Minh”, “I have not checked yet” hoặc “Let me confirm with HR”. Hãy ưu tiên câu hợp ngữ cảnh giao tiếp thay vì tìm từ lặp lại.',
            'Where is the signed contract? — Sarah took it to the legal department.',
            't-part2',
            12
          )
        ]
      },
      {
        id: 'messages',
        title: 'Đọc và đối chiếu thông tin',
        test: 't-part7',
        lessons: [
          lesson(
            notice,
            'Tìm chi tiết trong thông báo',
            'Đọc câu hỏi trước, xác định từ khóa rồi đối chiếu câu làm bằng chứng trong thông báo.',
            'Bước 1: Đọc câu hỏi để biết đối tượng cần tìm (visitors, employees, deadline). Bước 2: Dò nhanh cụm từ đồng nghĩa trong đoạn văn thay vì dịch từng từ từ đầu đến cuối.',
            'The entrance has moved to Oak Street. → Look for the new street name.',
            't-part7',
            15
          )
        ]
      }
    ]
  },
  {
    id: 'ielts',
    name: 'IELTS 6.5 · Phát triển bốn kỹ năng',
    target: 'IELTS 6.5',
    skills: ['Listening', 'Reading', 'Writing', 'Speaking'],
    description: 'Phát triển đủ bốn kỹ năng học thuật qua bài nghe, bài đọc, bài viết có đếm từ và bản ghi âm nói của chính bạn.',
    outcomes: [
      'Xác định thông tin mục tiêu trước khi nghe và phát hiện từ khóa gây nhiễu (distractors).',
      'Tóm lược ý chính đoạn văn học thuật để xử lý dạng Matching Headings trong Reading.',
      'Viết đoạn thân bài Task 2 có câu chủ đề rõ ràng và luyện nói Part 2 có ghi âm tự đối chiếu.'
    ],
    chapters: [
      {
        id: 'listening',
        title: 'Listening · Nghe có mục đích',
        test: 'i-listen',
        lessons: [
          lesson(
            library,
            'Nắm bắt chi tiết cần nghe',
            'Xác định loại thông tin cần tìm trước khi nghe và chú ý các từ chuyển hướng (but, so, actually).',
            'Trước khi băng chạy, gạch chân từ khóa câu hỏi (ví dụ: what should students bring). Chú ý cụm loại trừ như “we will provide X, so just bring Y”.',
            'Bring a pen, but leave your books at home. → Listen for the contrast.',
            'i-listen',
            10
          )
        ]
      },
      {
        id: 'reading',
        title: 'Reading · Đọc lấy ý chính',
        test: 'i-read',
        lessons: [
          lesson(
            city,
            'Chọn tiêu đề cho đoạn văn',
            'Tóm tắt nội dung bao quát của cả đoạn bằng một cụm danh từ thay vì chọn chi tiết nhỏ.',
            'Đọc câu đầu và câu cuối đoạn để nắm khung ý chính, sau đó kiểm tra xem các câu giữa có đang giải thích hay bổ sung ví dụ cho ý đó không.',
            'Shade, cooler streets and comfortable walks → Benefits of urban trees.',
            'i-read',
            12
          )
        ]
      },
      {
        id: 'writing',
        title: 'Writing Task 2 · Xây dựng lập luận',
        test: 'i-write',
        lessons: [
          lesson(
            essay,
            'Viết câu chủ đề cho đoạn thân bài',
            'Nêu một luận điểm rõ ràng ngay câu đầu đoạn để các câu giải thích và ví dụ bám sát theo.',
            'Một câu chủ đề tốt trả lời thẳng đề bài và chỉ chứa một ý trung tâm. Cấu trúc gợi ý: [Chủ thể] + [động từ tác động] + [lợi ích/hệ quả cụ thể].',
            'Public parks give urban residents an affordable place to exercise and socialize.',
            'i-write',
            15
          )
        ]
      },
      {
        id: 'speaking',
        title: 'Speaking Part 2 · Phát triển ý',
        test: 'i-speak',
        lessons: [
          lesson(
            talk,
            'Miêu tả một địa điểm',
            'Dùng 4 gợi ý trên cue card để triển khai câu trả lời mạch lạc trong 1–2 phút.',
            'Chia bài nói làm 4 ý ngắn: Giới thiệu địa điểm → Tần suất đến → Hoạt động học tập → Lý do yêu thích kèm một kỷ niệm hoặc chi tiết cụ thể.',
            'I usually study at a small library near my house because it is quiet and bright.',
            'i-speak',
            12
          )
        ]
      }
    ]
  }
];
