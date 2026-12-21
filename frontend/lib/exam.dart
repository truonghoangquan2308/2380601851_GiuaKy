import 'dart:async';
import 'package:flutter/material.dart';
import 'data.dart';
import 'main.dart';
import 'widgets.dart';

String mmss(int s) => '${(s ~/ 60).toString().padLeft(2, '0')}:${(s % 60).toString().padLeft(2, '0')}';

class ExamPage extends StatefulWidget {
  final Exam exam;
  const ExamPage(this.exam, {super.key});
  @override
  State<ExamPage> createState() => _ExamPageState();
}

class _ExamPageState extends State<ExamPage> {
  late int left = widget.exam.minutes * 60;
  int idx = 0;
  bool warned = false, done = false;
  Timer? timer;
  final qKey = GlobalKey();

  Question get q => sample[idx];

  @override
  void initState() {
    super.initState();
    timer = Timer.periodic(const Duration(seconds: 1), (_) {
      if (!mounted || done) return;
      setState(() => left--);
      if (left == 60 && !warned) {
        warned = true;
        showDialog(context: context, builder: (_) => const TimeWarning());
      }
      if (left <= 0) {
        done = true;
        timer?.cancel();
        Navigator.of(context).popUntil((r) => r is! DialogRoute);
        Navigator.pushReplacement(context, MaterialPageRoute(builder: (_) => ResultPage.timeout(widget.exam.title)));
      }
    });
  }

  @override
  void dispose() {
    timer?.cancel();
    super.dispose();
  }

  void submit() => sheet(context, (s) {
        final n = answers.length;
        Widget stat(String v, String l) => Expanded(child: Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [Text(v, style: t(24, w: FontWeight.w800)), Text(l, style: t(12, w: FontWeight.w600, c: muted))]), color: canvas, pad: const EdgeInsets.all(12), radius: 12));
        return Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
          const Eyebrow('Kiểm tra trước khi nộp'),
          const SizedBox(height: 6),
          Text('Xác nhận nộp bài', style: t(26, w: FontWeight.w800)),
          const SizedBox(height: 14),
          Row(children: [stat('100', 'Tổng số câu'), const SizedBox(width: 8), stat('$n', 'Đã trả lời'), const SizedBox(width: 8), stat('${100 - n}', 'Chưa trả lời')]),
          const SizedBox(height: 14),
          Box(Text('Nếu còn câu bỏ trống, các câu đó sẽ được ghi nhận là bỏ qua. Bạn không thể đổi đáp án sau khi nộp.', style: t(14, c: warn, h: 1.4)), color: warnBg, line: null, radius: 12),
          const SizedBox(height: 16),
          Btn('Xác nhận nộp bài', () {
            Navigator.pop(s);
            done = true;
            Navigator.pushReplacement(context, MaterialPageRoute(builder: (_) => const ResultPage(title: 'TOEIC Reading Practice 01', correct: 78, secs: 3758)));
          }),
          const SizedBox(height: 10),
          Btn('Tiếp tục làm bài', () => Navigator.pop(s), primary: false),
        ]);
      });

  void jump(int no) {
    final i = sample.indexWhere((e) => e.no == no);
    if (i >= 0) setState(() => idx = i);
  }

  Future<void> openGrid() async {
    final no = await Navigator.push<int>(context, MaterialPageRoute(builder: (_) => GridPage(q.no)));
    if (no != null) jump(no);
  }

  Widget option(int i) {
    final on = answers[q.no] == i;
    return Padding(
      padding: const EdgeInsets.only(bottom: 10),
      child: InkWell(
        borderRadius: BorderRadius.circular(14),
        onTap: () => setState(() => on ? answers.remove(q.no) : answers[q.no] = i),
        child: Box(Row(children: [
          Container(width: 30, height: 30, alignment: Alignment.center, decoration: BoxDecoration(color: on ? action : selected, borderRadius: BorderRadius.circular(8)), child: Text('ABCD'[i], style: t(13, w: FontWeight.w800, c: on ? Colors.white : action))),
          const SizedBox(width: 12),
          Expanded(child: Text(q.options[i], style: t(16, w: on ? FontWeight.w700 : FontWeight.w500))),
        ]), color: on ? selected : Colors.white, line: on ? action : border, pad: const EdgeInsets.all(12), radius: 14),
      ),
    );
  }

  @override
  Widget build(BuildContext c) {
    final hasDoc = q.docBody != null;
    final group = sample.where((e) => e.part == q.part && e.docTitle == q.docTitle).toList();
    final idxPart = [5, 6, 7].indexOf(q.part);
    return PopScope(
      canPop: false,
      child: Scaffold(
        body: SafeArea(
          child: Column(children: [
            Container(
              color: Colors.white,
              padding: const EdgeInsets.fromLTRB(20, 12, 20, 8),
              child: Column(children: [
                Row(children: [
                  Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [const Eyebrow('Đang làm bài'), Text(widget.exam.title, style: t(16, w: FontWeight.w800))])),
                  Container(
                    height: 48, padding: const EdgeInsets.symmetric(horizontal: 12),
                    decoration: BoxDecoration(color: left <= 60 ? warnBg : selected, borderRadius: BorderRadius.circular(12)),
                    child: Row(children: [Icon(Icons.schedule, size: 18, color: left <= 60 ? warn : action), const SizedBox(width: 6), Text(mmss(left), style: t(16, w: FontWeight.w800, c: left <= 60 ? warn : action))]),
                  ),
                  const SizedBox(width: 8),
                  IconTile(Icons.grid_view, onTap: openGrid),
                ]),
                const SizedBox(height: 10),
                Row(children: [for (var i = 0; i < 3; i++) Expanded(flex: i == 0 ? 3 : i == 1 ? 1 : 3, child: Container(height: 4, margin: EdgeInsets.only(right: i < 2 ? 4 : 0), decoration: BoxDecoration(color: i == idxPart ? action : const Color(0xFFDCE4F0), borderRadius: BorderRadius.circular(2))))]),
              ]),
            ),
            Expanded(
              child: ListView(padding: const EdgeInsets.all(20), children: [
                Row(children: [Pill('PART ${q.part}'), const SizedBox(width: 10), Text('Câu ${q.no} / 100', style: t(14, w: FontWeight.w600, c: muted))]),
                const SizedBox(height: 12),
                if (hasDoc) ...[
                  Row(children: [
                    Expanded(child: InkWell(onTap: () => Scrollable.ensureVisible(qKey.currentContext!, duration: const Duration(milliseconds: 250)), child: Container(height: 44, alignment: Alignment.center, decoration: BoxDecoration(color: selected, borderRadius: BorderRadius.circular(12)), child: Text('Đến câu hỏi ↓', style: t(13, w: FontWeight.w700, c: action))))),
                    for (final g in group) Padding(
                      padding: const EdgeInsets.only(left: 8),
                      child: InkWell(onTap: () => jump(g.no), child: Container(width: 46, height: 44, alignment: Alignment.center, decoration: BoxDecoration(color: g.no == q.no ? navy : selected, borderRadius: BorderRadius.circular(12)), child: Text('${g.no}', style: t(14, w: FontWeight.w800, c: g.no == q.no ? Colors.white : action)))),
                    ),
                  ]),
                  const SizedBox(height: 12),
                  Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                    Row(children: [const Icon(Icons.description_outlined, size: 16, color: action), const SizedBox(width: 6), Eyebrow(q.docLabel!)]),
                    const SizedBox(height: 8),
                    Text(q.docTitle!, style: t(21, w: FontWeight.w800)),
                    const SizedBox(height: 6),
                    Text(q.docMeta!, style: t(12.5, w: FontWeight.w700, c: muted, h: 1.4)),
                    const SizedBox(height: 8),
                    Text(q.docBody!, style: t(16, h: 1.4)),
                  ])),
                  const SizedBox(height: 12),
                ],
                Box(key: qKey, Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  Text(q.kind, style: t(13, c: muted)),
                  const SizedBox(height: 6),
                  Text(q.prompt, style: t(hasDoc ? 19 : 22, w: FontWeight.w800, h: 1.25)),
                ])),
                const SizedBox(height: 12),
                for (var i = 0; i < 4; i++) option(i),
                if (!hasDoc) Padding(padding: const EdgeInsets.only(top: 6), child: Text('Chạm lại đáp án đã chọn để bỏ chọn.', style: t(13, c: muted))),
              ]),
            ),
            Container(
              color: Colors.white,
              padding: const EdgeInsets.fromLTRB(20, 10, 20, 12),
              child: Column(mainAxisSize: MainAxisSize.min, children: [
                Row(children: [
                  Expanded(child: Btn('‹  Câu trước', idx > 0 ? () => setState(() => idx--) : null, primary: false)),
                  const SizedBox(width: 10),
                  Expanded(child: Btn('Câu tiếp theo  ›', idx < sample.length - 1 ? () => setState(() => idx++) : null, primary: false)),
                ]),
                const SizedBox(height: 10),
                Btn('Nộp bài', submit),
              ]),
            ),
          ]),
        ),
      ),
    );
  }
}

class TimeWarning extends StatelessWidget {
  const TimeWarning({super.key});
  @override
  Widget build(BuildContext c) => Dialog(
        backgroundColor: Colors.white,
        insetPadding: const EdgeInsets.all(20),
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(20)),
        child: Padding(
          padding: const EdgeInsets.all(18),
          child: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.start, children: [
            Container(width: 48, height: 48, decoration: BoxDecoration(color: warnBg, borderRadius: BorderRadius.circular(12)), child: const Icon(Icons.warning_amber_rounded, color: warn)),
            const SizedBox(height: 14),
            const Eyebrow('Cảnh báo thời gian', color: warn),
            const SizedBox(height: 6),
            Text('Sắp hết giờ', style: t(26, w: FontWeight.w800)),
            const SizedBox(height: 12),
            Box(Row(children: [const Icon(Icons.schedule, size: 18, color: warn), const SizedBox(width: 8), Text('Còn lại ', style: t(14, w: FontWeight.w600, c: warn)), Text('dưới 1 phút', style: t(16, w: FontWeight.w800, c: warn))]), color: warnBg, line: null, pad: const EdgeInsets.all(12), radius: 12),
            const SizedBox(height: 12),
            Text('Hệ thống sẽ tự động nộp bài khi đồng hồ về 00:00.', style: t(15, c: muted, h: 1.4)),
            const SizedBox(height: 14),
            Btn('Tiếp tục làm bài', () => Navigator.pop(c), primary: false),
          ]),
        ),
      );
}

class GridPage extends StatelessWidget {
  final int current;
  const GridPage(this.current, {super.key});

  Widget tile(BuildContext c, int n) {
    final cur = n == current, avail = byNo(n) != null, ans = answers.containsKey(n);
    return InkWell(
      borderRadius: BorderRadius.circular(10),
      onTap: () => avail ? Navigator.pop(c, n) : ScaffoldMessenger.of(c).showSnackBar(const SnackBar(content: Text('Bản mẫu chỉ có câu 1, 2, 31, 32, 47 và 48.'))),
      child: Container(
        width: 46, height: 46, alignment: Alignment.center,
        decoration: BoxDecoration(color: cur ? navy : ans ? selected : avail ? Colors.white : canvas, borderRadius: BorderRadius.circular(10), border: Border.all(color: cur ? navy : border)),
        child: Text('$n', style: t(15, w: avail ? FontWeight.w800 : FontWeight.w500, c: cur ? Colors.white : avail ? action : muted)),
      ),
    );
  }

  @override
  Widget build(BuildContext c) => Scaffold(
        body: SafeArea(
          child: ListView(padding: const EdgeInsets.all(20), children: [
            const PageHead('Danh sách câu hỏi', icon: Icons.close),
            const SizedBox(height: 18),
            Row(crossAxisAlignment: CrossAxisAlignment.end, children: [Text('${answers.length}', style: t(28, w: FontWeight.w800, c: action)), const SizedBox(width: 8), Padding(padding: const EdgeInsets.only(bottom: 4), child: Text('/ 100 câu đã trả lời', style: t(15, w: FontWeight.w600)))]),
            const SizedBox(height: 12),
            Row(children: const [Pill('Đã trả lời'), SizedBox(width: 8), Pill('Chưa trả lời', bg: Colors.white, fg: navy), SizedBox(width: 8), Pill('Câu hiện tại', bg: navy, fg: Colors.white)]),
            const SizedBox(height: 12),
            Text('Có thể thử câu 1, 2, 31, 32, 47 và 48 trong bản mẫu.', style: t(13.5, c: muted)),
            for (final p in parts) ...[
              const SizedBox(height: 18),
              Text('Part ${p.$1}  ·  Câu ${p.$4}–${p.$5}', style: t(17, w: FontWeight.w800)),
              const SizedBox(height: 10),
              Wrap(spacing: 8, runSpacing: 8, children: [for (var n = p.$4; n <= p.$5; n++) tile(c, n)]),
            ],
          ]),
        ),
      );
}

class ResultPage extends StatelessWidget {
  final String title;
  final int correct, secs;
  final bool timedOut;
  const ResultPage({super.key, required this.title, required this.correct, required this.secs}) : timedOut = false;
  const ResultPage.timeout(this.title, {super.key}) : correct = 78, secs = 4500, timedOut = true;

  Widget stat(String v, String l) => Expanded(child: Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [Text(v, style: t(24, w: FontWeight.w800)), Text(l, style: t(13, c: muted))]), pad: const EdgeInsets.all(14), radius: 14));

  @override
  Widget build(BuildContext c) {
    if (timedOut) return const _TimeUp();
    final skipped = 8, wrong = 100 - correct - skipped;
    return Scaffold(
      body: SafeArea(
        child: Column(children: [
          Expanded(
            child: ListView(padding: const EdgeInsets.all(20), children: [
              Text('Kết quả bài thi', style: t(28, w: FontWeight.w800)),
              const SizedBox(height: 14),
              Box(Row(children: [
                SizedBox(width: 86, height: 86, child: Stack(alignment: Alignment.center, children: [
                  SizedBox(width: 86, height: 86, child: CircularProgressIndicator(value: correct / 100, strokeWidth: 8, color: const Color(0xFF8FADF5), backgroundColor: const Color(0xFF2A3B63))),
                  Text('$correct%', style: t(20, w: FontWeight.w800, c: Colors.white)),
                ])),
                const SizedBox(width: 18),
                Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [const Eyebrow('Tỷ lệ trả lời đúng', color: Color(0xFFAEBEE0)), Text('$correct/100', style: t(34, w: FontWeight.w800, c: Colors.white)), Text(title, style: t(13.5, c: const Color(0xFFAEBEE0)))])),
              ]), color: navy, line: null, radius: 20, pad: const EdgeInsets.all(20)),
              const SizedBox(height: 8),
              Text('Dữ liệu chấm điểm minh họa · Không quy đổi điểm TOEIC', style: t(12, c: muted)),
              const SizedBox(height: 8),
              Row(children: [stat('$correct', 'Câu đúng'), const SizedBox(width: 8), stat('$wrong', 'Câu sai')]),
              const SizedBox(height: 8),
              Row(children: [stat('$skipped', 'Bỏ qua'), const SizedBox(width: 8), stat(mmss(secs), 'Thời gian (mm:ss)')]),
              const SizedBox(height: 14),
              Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                Text('Kết quả theo Part', style: t(19, w: FontWeight.w800)),
                const SizedBox(height: 8),
                for (final p in const [(5, 'Hoàn thành câu', '24 / 30'), (6, 'Hoàn thành đoạn', '12 / 16'), (7, 'Đọc hiểu', '42 / 54')])
                  Padding(padding: const EdgeInsets.symmetric(vertical: 5), child: Row(children: [Pill('Part ${p.$1}'), const SizedBox(width: 8), Expanded(child: Text(p.$2, style: t(15))), Text(p.$3, style: t(15, w: FontWeight.w800, c: action))])),
              ])),
            ]),
          ),
          Container(
            color: Colors.white,
            padding: const EdgeInsets.fromLTRB(20, 12, 20, 12),
            child: Column(mainAxisSize: MainAxisSize.min, children: [
              Btn('Xem lại đáp án', () => Navigator.push(c, MaterialPageRoute(builder: (_) => const ReviewPage()))),
              const SizedBox(height: 10),
              Row(children: [
                Expanded(child: Btn('Về trang chủ', () { tab.value = 0; Navigator.popUntil(c, (r) => r.isFirst); }, primary: false)),
                const SizedBox(width: 10),
                Expanded(child: Btn('Lịch sử thi', () { tab.value = 2; Navigator.popUntil(c, (r) => r.isFirst); }, primary: false)),
              ]),
            ]),
          ),
        ]),
      ),
    );
  }
}

class _TimeUp extends StatelessWidget {
  const _TimeUp();
  @override
  Widget build(BuildContext c) => Scaffold(
        body: SafeArea(
          child: ListView(padding: const EdgeInsets.all(20), children: [
            const SizedBox(height: 40),
            Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
              Container(width: 52, height: 52, decoration: BoxDecoration(color: successBg, borderRadius: BorderRadius.circular(14)), child: const Icon(Icons.check, color: success)),
              const SizedBox(height: 14),
              const Eyebrow('Đã tự động nộp', color: success),
              const SizedBox(height: 6),
              Text('Đã hết thời gian làm bài', style: t(26, w: FontWeight.w800, h: 1.15)),
              const SizedBox(height: 10),
              Text('Hệ thống đã thu bài và khóa tất cả đáp án. Bạn không thể chỉnh sửa bài làm nữa.', style: t(15, c: muted, h: 1.4)),
              const SizedBox(height: 12),
              const Pill('00:00 · Đã khóa', bg: warnBg, fg: warn),
            ]), pad: const EdgeInsets.all(18)),
            const SizedBox(height: 12),
            Btn('Xem kết quả', () => Navigator.pushReplacement(c, MaterialPageRoute(builder: (_) => const ResultPage(title: 'TOEIC Reading Practice 01', correct: 78, secs: 4500)))),
          ]),
        ),
      );
}

class ReviewPage extends StatelessWidget {
  const ReviewPage({super.key});
  @override
  Widget build(BuildContext c) => Scaffold(
        body: SafeArea(
          child: ListView(padding: const EdgeInsets.all(20), children: [
            const PageHead('Xem lại đáp án'),
            const SizedBox(height: 6),
            Text('Chỉ hiển thị khi hệ thống cho phép.', style: t(14.5, c: muted)),
            const SizedBox(height: 16),
            Box(Text('Ví dụ minh họa bài làm đã chấm, không phải đáp án trong phiên đang thi.', style: t(14, c: action, h: 1.4)), color: selected, line: null, radius: 14),
            const SizedBox(height: 12),
            for (final q in sample) Padding(
              padding: const EdgeInsets.only(bottom: 12),
              child: Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                Eyebrow('Part ${q.part}  /  Câu ${q.no}'),
                const SizedBox(height: 8),
                Text(q.prompt, style: t(20, w: FontWeight.w800, h: 1.25)),
                const SizedBox(height: 12),
                Builder(builder: (_) {
                  final a = answers[q.no];
                  final ok = a == q.correct;
                  return Box(Text(a == null ? 'Bạn chưa chọn đáp án' : 'Bạn đã chọn: ${'ABCD'[a]}. ${q.options[a]}', style: t(14, w: FontWeight.w700, c: a == null ? warn : ok ? success : danger)), color: a == null ? warnBg : ok ? successBg : const Color(0xFFFCE9EB), line: null, pad: const EdgeInsets.all(12), radius: 10);
                }),
                const SizedBox(height: 8),
                Box(Text('Đáp án hệ thống: ${'ABCD'[q.correct]}. ${q.options[q.correct]}', style: t(14, w: FontWeight.w700, c: action)), color: selected, line: null, pad: const EdgeInsets.all(12), radius: 10),
              ])),
            ),
          ]),
        ),
      );
}
