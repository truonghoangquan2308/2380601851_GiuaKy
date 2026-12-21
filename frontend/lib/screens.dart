import 'package:flutter/material.dart';
import 'data.dart';
import 'exam.dart';
import 'main.dart';
import 'widgets.dart';

class Avatar extends StatelessWidget {
  final double size;
  const Avatar({super.key, required this.size});
  @override
  Widget build(BuildContext c) => Container(width: size, height: size, decoration: const BoxDecoration(color: Color(0xFFD7E1FA), shape: BoxShape.circle), child: Icon(Icons.face_3, size: size * .8, color: const Color(0xFF3B4A6B)));
}

class SectionHead extends StatelessWidget {
  final String title;
  final int goTab;
  const SectionHead(this.title, this.goTab, {super.key});
  @override
  Widget build(BuildContext c) => Padding(
        padding: const EdgeInsets.fromLTRB(0, 24, 0, 12),
        child: Row(children: [
          Expanded(child: Text(title, style: t(22, w: FontWeight.w800))),
          InkWell(onTap: () => tab.value = goTab, child: Row(children: [Text('Xem tất cả', style: t(14, w: FontWeight.w700, c: action)), const Icon(Icons.chevron_right, color: action, size: 20)])),
        ]),
      );
}

void openDetail(BuildContext c, Exam e) => Navigator.push(c, MaterialPageRoute(builder: (_) => ExamDetail(e)));

class HomeTab extends StatelessWidget {
  const HomeTab({super.key});
  Widget stat(IconData i, String v, String l) => Expanded(child: Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [Icon(i, color: action, size: 18), const SizedBox(height: 6), Text(v, style: t(24, w: FontWeight.w800)), Text(l, style: t(12.5, c: muted))]), pad: const EdgeInsets.all(12), radius: 14));

  @override
  Widget build(BuildContext c) => ListView(padding: const EdgeInsets.fromLTRB(20, 12, 20, 20), children: [
        Row(children: [
          const Avatar(size: 52),
          const SizedBox(width: 12),
          Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [Text('Chào buổi sáng,', style: t(14, c: muted)), Text('Nguyễn Minh Anh', style: t(21, w: FontWeight.w800))])),
          IconTile(Icons.notifications_none, size: 48, onTap: () => sheet(c, (c) => Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                Text('Thông báo', style: t(26, w: FontWeight.w800)),
                const SizedBox(height: 14),
                Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [Text('Đề Reading mới đã được mở', style: t(16, w: FontWeight.w700, c: action)), const SizedBox(height: 4), Text('Bạn có thể tham gia TOEIC Reading Practice 01 trong mục Đề thi.', style: t(14, c: muted, h: 1.4))]), color: selected, line: null, radius: 14),
                const SizedBox(height: 14),
                Btn('Xem đề thi', () { Navigator.pop(c); tab.value = 1; }, primary: false),
                const SizedBox(height: 10),
                Btn('Đóng', () => Navigator.pop(c), primary: false),
              ]))),
        ]),
        const SizedBox(height: 16),
        Box(Row(children: [
          Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
            const Eyebrow('Luyện thi Reading', color: Color(0xFFAEBEE0)),
            const SizedBox(height: 6),
            Text('Sẵn sàng chinh phục TOEIC Reading?', style: t(24, w: FontWeight.w800, c: Colors.white, h: 1.15)),
            const SizedBox(height: 16),
            SizedBox(width: 170, child: Btn('Bắt đầu luyện thi', () => openDetail(c, exams[0]))),
          ])),
          const SizedBox(width: 8),
          const Icon(Icons.auto_stories, size: 92, color: Color(0xFFFFF6E3)),
        ]), color: navy, line: null, radius: 20, pad: const EdgeInsets.all(20)),
        const SizedBox(height: 8),
        Row(children: [stat(Icons.check, '03', 'Đã hoàn thành'), const SizedBox(width: 8), stat(Icons.gps_fixed, '74/100', 'Điểm TB'), const SizedBox(width: 8), stat(Icons.schedule, '78/100', 'Bài gần nhất')]),
        SectionHead('Đề thi mới', 1),
        ExamRow(exams[0]),
        SectionHead('Lịch sử gần đây', 2),
        HistRow(history[0]),
      ]);
}

class ExamRow extends StatelessWidget {
  final Exam e;
  const ExamRow(this.e, {super.key});
  @override
  Widget build(BuildContext c) => InkWell(
        onTap: () => openDetail(c, e),
        child: Box(Row(children: [
          const IconTile(Icons.description_outlined, size: 44),
          const SizedBox(width: 12),
          Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [Text(e.title, style: t(16, w: FontWeight.w800)), Text('${e.questions} câu · ${e.minutes} phút', style: t(13.5, c: muted))])),
          const Icon(Icons.chevron_right, color: action),
        ]), pad: const EdgeInsets.all(12), radius: 14),
      );
}

class HistRow extends StatelessWidget {
  final Attempt a;
  const HistRow(this.a, {super.key});
  @override
  Widget build(BuildContext c) => Box(Row(children: [
        const IconTile(Icons.schedule, size: 44),
        const SizedBox(width: 12),
        Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [Text(a.examTitle, style: t(16, w: FontWeight.w800)), Text(a.date, style: t(13.5, c: muted))])),
        Pill('${a.correct}/100'),
      ]), pad: const EdgeInsets.all(12), radius: 14);
}

class ExamsTab extends StatefulWidget {
  const ExamsTab({super.key});
  @override
  State<ExamsTab> createState() => _ExamsTabState();
}

class _ExamsTabState extends State<ExamsTab> {
  bool newest = true;
  String q = '';

  void filter() => sheet(context, (c) => Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
        Text('Bộ lọc đề thi', style: t(24, w: FontWeight.w800)),
        const SizedBox(height: 6),
        Text('Sắp xếp theo thời gian phát hành', style: t(14.5, c: muted)),
        const SizedBox(height: 14),
        Btn('Mới nhất trước', () { setState(() => newest = true); Navigator.pop(c); }, primary: false),
        const SizedBox(height: 10),
        Btn('Cũ nhất trước', () { setState(() => newest = false); Navigator.pop(c); }, primary: false),
        const SizedBox(height: 10),
        Btn('Đóng bộ lọc', () => Navigator.pop(c)),
      ]));

  @override
  Widget build(BuildContext c) {
    final list = exams.where((e) => e.title.toLowerCase().contains(q.toLowerCase())).toList();
    if (!newest) list.sort((a, b) => a.code.compareTo(b.code));
    return Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
      Container(
        color: Colors.white,
        padding: const EdgeInsets.fromLTRB(20, 16, 20, 14),
        width: double.infinity,
        child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [Text('Đề thi', style: t(28, w: FontWeight.w800)), Text('Các đề được giảng viên mở cho bạn.', style: t(14.5, c: muted))]),
      ),
      Expanded(
        child: ListView(padding: const EdgeInsets.all(20), children: [
          Row(children: [
            Expanded(
              child: TextField(
                onChanged: (v) => setState(() => q = v),
                decoration: InputDecoration(hintText: 'Tìm kiếm đề thi', prefixIcon: const Icon(Icons.search, color: muted), filled: true, fillColor: Colors.white, contentPadding: EdgeInsets.zero, border: OutlineInputBorder(borderRadius: BorderRadius.circular(12), borderSide: const BorderSide(color: border)), enabledBorder: OutlineInputBorder(borderRadius: BorderRadius.circular(12), borderSide: const BorderSide(color: border))),
              ),
            ),
            const SizedBox(width: 10),
            IconTile(Icons.tune, size: 48, onTap: filter),
          ]),
          const SizedBox(height: 16),
          Row(children: [
            Expanded(child: Text('${list.length} đề có thể tham gia', style: t(13.5, c: muted))),
            InkWell(onTap: filter, child: Row(children: [Text(newest ? 'Mới nhất' : 'Cũ nhất', style: t(14, w: FontWeight.w700, c: action)), const SizedBox(width: 4), const Icon(Icons.filter_list, size: 16, color: action)])),
          ]),
          const SizedBox(height: 12),
          for (final e in list) Padding(
            padding: const EdgeInsets.only(bottom: 12),
            child: Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
              Row(children: [Expanded(child: Eyebrow('Reading / ${e.code}')), const Pill('Có thể tham gia', bg: successBg, fg: success)]),
              const SizedBox(height: 8),
              Text(e.title, style: t(19, w: FontWeight.w800)),
              const SizedBox(height: 6),
              Text('${e.questions} câu  ·  ${e.minutes} phút', style: t(14.5, c: muted)),
              const SizedBox(height: 4),
              Text('Phát hành: ${e.published}', style: t(13, c: muted)),
              const SizedBox(height: 12),
              Btn('Xem chi tiết', () => openDetail(c, e), primary: false),
            ])),
          ),
        ]),
      ),
    ]);
  }
}

class HistoryTab extends StatelessWidget {
  const HistoryTab({super.key});
  @override
  Widget build(BuildContext c) => Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
        Container(
          color: Colors.white,
          padding: const EdgeInsets.fromLTRB(20, 16, 20, 14),
          width: double.infinity,
          child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [Text('Lịch sử thi', style: t(28, w: FontWeight.w800)), Text('Xem lại các lần làm bài đã hoàn thành.', style: t(14.5, c: muted))]),
        ),
        Expanded(
          child: ListView(padding: const EdgeInsets.all(20), children: [
            for (final a in history) Padding(
              padding: const EdgeInsets.only(bottom: 12),
              child: Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                Row(children: [Expanded(child: Text(a.date, style: t(13.5, w: FontWeight.w700, c: muted))), Pill('${a.correct}/100')]),
                const SizedBox(height: 6),
                Text(a.examTitle, style: t(18, w: FontWeight.w800)),
                const SizedBox(height: 4),
                Text('${a.correct} câu đúng · ${a.duration}', style: t(14.5, c: muted)),
                const SizedBox(height: 12),
                Btn('Xem chi tiết', () => Navigator.push(c, MaterialPageRoute(builder: (_) => ResultPage(title: a.examTitle, correct: a.correct, secs: a.secs))), primary: false),
              ])),
            ),
          ]),
        ),
      ]);
}

class ExamDetail extends StatelessWidget {
  final Exam e;
  const ExamDetail(this.e, {super.key});
  @override
  Widget build(BuildContext c) => Scaffold(
        body: SafeArea(
          child: Column(children: [
            Expanded(
              child: ListView(padding: const EdgeInsets.all(20), children: [
                const PageHead('Chi tiết đề thi'),
                const SizedBox(height: 16),
                Box(Row(children: [
                  Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                    const Eyebrow('Đề thi Reading', color: Color(0xFFAEBEE0)),
                    const SizedBox(height: 6),
                    Text(e.title, style: t(24, w: FontWeight.w800, c: Colors.white, h: 1.15)),
                    const SizedBox(height: 6),
                    Text('${e.questions} câu · ${e.minutes} phút', style: t(14, c: const Color(0xFFAEBEE0))),
                  ])),
                  const Icon(Icons.auto_stories, size: 76, color: Color(0xFFFFF6E3)),
                ]), color: navy, line: null, radius: 20, pad: const EdgeInsets.all(18)),
                const SizedBox(height: 14),
                Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  Text('Cấu trúc bài thi', style: t(20, w: FontWeight.w800)),
                  const SizedBox(height: 8),
                  for (final p in parts) Padding(
                    padding: const EdgeInsets.symmetric(vertical: 5),
                    child: Row(children: [Pill('Part ${p.$1}'), const SizedBox(width: 8), Expanded(child: Text(p.$2, style: t(15))), Text('${p.$3} câu', style: t(15, w: FontWeight.w700, c: muted))]),
                  ),
                ])),
                const SizedBox(height: 14),
                Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  Text('Lưu ý trước khi thi', style: t(17, w: FontWeight.w800, c: warn)),
                  const SizedBox(height: 8),
                  for (final s in ['Kiểm tra kết nối trước khi thi.', 'Không thể đổi đáp án sau khi nộp bài hoặc hết giờ.', 'Hệ thống tự động thu bài khi hết thời gian.'])
                    Padding(padding: const EdgeInsets.only(top: 6), child: Text('•  $s', style: t(14.5, c: warn, h: 1.4))),
                ]), color: warnBg, line: null, radius: 16),
              ]),
            ),
            Padding(
              padding: const EdgeInsets.all(20),
              child: Btn('Bắt đầu làm bài', () => sheet(c, (s) => Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                    const Eyebrow('Sẵn sàng làm bài'),
                    const SizedBox(height: 6),
                    Text('Bắt đầu bài thi?', style: t(26, w: FontWeight.w800)),
                    const SizedBox(height: 8),
                    Text('Bạn có ${e.minutes} phút cho ${e.questions} câu. Đồng hồ bắt đầu ngay khi bạn xác nhận.', style: t(15, c: muted, h: 1.4)),
                    const SizedBox(height: 18),
                    Btn('Bắt đầu làm bài', () { Navigator.pop(s); answers.clear(); Navigator.push(c, MaterialPageRoute(builder: (_) => ExamPage(e))); }),
                    const SizedBox(height: 10),
                    Btn('Chưa bắt đầu', () => Navigator.pop(s), primary: false),
                  ]))),
            ),
          ]),
        ),
      );
}
