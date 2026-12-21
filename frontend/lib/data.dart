// Dữ liệu mẫu minh họa. Chưa nối API: xem docs/FIGMA-IMPLEMENTATION-MAP.md mục 5.
class Question {
  final int no, part;
  final String prompt, kind;
  final List<String> options;
  final int correct;
  final String? docLabel, docTitle, docMeta, docBody; // đoạn văn (Part 6/7)
  const Question(this.no, this.part, this.kind, this.prompt, this.options, this.correct,
      {this.docLabel, this.docTitle, this.docMeta, this.docBody});
}

class Exam {
  final String code, title, published;
  final int questions, minutes;
  const Exam(this.code, this.title, this.published, {this.questions = 100, this.minutes = 75});
}

class Attempt {
  final String date, examTitle;
  final int correct, secs;
  const Attempt(this.date, this.examTitle, this.correct, this.secs);
  String get duration => '${secs ~/ 60} phút ${(secs % 60).toString().padLeft(2, '0')} giây';
}

const exams = [
  Exam('01', 'TOEIC Reading Practice 01', '20/12/2026'),
  Exam('02', 'TOEIC Reading Practice 02', '16/12/2026'),
];

const history = [
  Attempt('20/12/2026', 'TOEIC Reading Practice 01', 78, 3758),
  Attempt('15/12/2026', 'TOEIC Reading Practice 02', 74, 3912),
  Attempt('10/12/2026', 'TOEIC Reading Practice 01', 70, 4085),
];

const parts = [(5, 'Hoàn thành câu', 30, 1, 30), (6, 'Hoàn thành đoạn văn', 16, 31, 46), (7, 'Đọc hiểu', 54, 47, 100)];

const _p6 = 'The east entrance (31) ______ next Monday while the security system is upgraded. '
    '(32) ______, please use the main entrance on Pine Street.\n\n'
    'The work is expected to finish by 4:00 p.m. Thank you for your cooperation.';

const _p7 = 'Friday’s reading strategies workshop will take place in Room B204 rather than Room A106. '
    'The start time remains 10:00 a.m.\n\nSpace is limited. Please confirm your attendance by '
    'Thursday at 5:00 p.m. Bring your student ID for check-in.';

// Bản mẫu chỉ có 6 câu đại diện Part 5–7.
const sample = [
  Question(1, 5, 'Hoàn thành câu', 'The quarterly report must be ______ to the finance department by Friday.',
      ['submit', 'submitted', 'submitting', 'submission'], 1),
  Question(2, 5, 'Hoàn thành câu', 'Ms. Tran ______ the new client at the airport yesterday.',
      ['meets', 'meeting', 'met', 'will meet'], 2),
  Question(31, 6, 'Chọn một đáp án', 'Which option best completes blank (31)?',
      ['will be closed', 'has closed', 'closing', 'closes'], 0,
      docLabel: 'EMAIL NỘI BỘ', docTitle: 'Maintenance notice', docMeta: 'To: All employees\nFrom: Facilities Team', docBody: _p6),
  Question(32, 6, 'Chọn một đáp án', 'Which option best completes blank (32)?',
      ['Therefore', 'During this time', 'For example', 'Otherwise'], 1,
      docLabel: 'EMAIL NỘI BỘ', docTitle: 'Maintenance notice', docMeta: 'To: All employees\nFrom: Facilities Team', docBody: _p6),
  Question(47, 7, 'Chọn một đáp án', 'What is the purpose of the notice?',
      ['To cancel a workshop', 'To announce a room change', 'To request payment', 'To introduce a speaker'], 1,
      docLabel: '01 / THÔNG BÁO', docTitle: 'Workshop room update', docMeta: 'Student Learning Center · 18 December', docBody: _p7),
  Question(48, 7, 'Chọn một đáp án', 'What should students bring to the workshop?',
      ['A laptop', 'A printed ticket', 'Their student ID', 'A reading list'], 2,
      docLabel: '01 / THÔNG BÁO', docTitle: 'Workshop room update', docMeta: 'Student Learning Center · 18 December', docBody: _p7),
];

Question? byNo(int n) {
  for (final q in sample) {
    if (q.no == n) return q;
  }
  return null;
}

// Trạng thái phiên làm bài (một phiên duy nhất, đủ cho prototype).
final answers = <int, int>{}; // số câu -> đáp án chọn
