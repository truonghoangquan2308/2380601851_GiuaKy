import 'dart:async';
import 'package:material_ui/material_ui.dart';
import 'app_state.dart';
import 'api_service.dart';
import 'widgets.dart';

String mmss(int seconds) => '${(seconds ~/ 60).toString().padLeft(2, '0')}:${(seconds % 60).toString().padLeft(2, '0')}';

class ExamDetail extends StatefulWidget {
  final ApiSession session;
  const ExamDetail({super.key, required this.session});

  @override
  State<ExamDetail> createState() => _ExamDetailState();
}

class _ExamDetailState extends State<ExamDetail> {
  bool _starting = false;

  Future<void> _start() async {
    setState(() => _starting = true);
    try {
      final attempt = await ApiService().startAttempt(widget.session.id);
      if (!mounted) return;
      if (attempt.status == 'InProgress') {
        await Navigator.push(context, MaterialPageRoute(builder: (_) => ExamPage(attempt: attempt)));
      } else {
        final result = await ApiService().getResult(attempt.id);
        if (!mounted) return;
        await Navigator.push(context, MaterialPageRoute(builder: (_) => ResultPage(result: result, examTitle: attempt.examTitle)));
      }
    } catch (error) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(error.toString())));
    } finally {
      if (mounted) setState(() => _starting = false);
    }
  }

  @override
  Widget build(BuildContext context) => Scaffold(
        body: SafeArea(
          child: Column(children: [
            Expanded(
              child: ListView(padding: const EdgeInsets.all(20), children: [
                const PageHead('Hướng dẫn trước khi thi'),
                const SizedBox(height: 16),
                Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  const Eyebrow('Ca thi TOEIC Reading', color: Color(0xFFAEBEE0)),
                  const SizedBox(height: 8),
                  Text(widget.session.name, style: t(22, w: FontWeight.w800, c: Colors.white)),
                  const SizedBox(height: 6),
                  Text(widget.session.examTitle, style: t(15, c: const Color(0xFFAEBEE0))),
                ]), color: navy, line: null),
                const SizedBox(height: 14),
                Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  Text('Thông tin bài thi', style: t(19, w: FontWeight.w800)),
                  const SizedBox(height: 10),
                  Text('${widget.session.totalQuestions} câu hỏi', style: t(15)),
                  const SizedBox(height: 5),
                  Text('${widget.session.durationMinutes} phút; thời hạn được tính từ Backend.', style: t(15)),
                  const SizedBox(height: 5),
                  Text('Ca thi kết thúc lúc ${widget.session.endAt.toLocal()}.', style: t(14, c: muted)),
                ])),
                const SizedBox(height: 14),
                Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  Text('Lưu ý', style: t(18, w: FontWeight.w800, c: warn)),
                  const SizedBox(height: 8),
                  Text('• Đáp án và thứ tự lựa chọn được lưu bởi máy chủ.', style: t(14, c: warn)),
                  const SizedBox(height: 5),
                  Text('• Thời gian hết hạn do máy chủ quyết định; bài sẽ tự nộp khi hết giờ.', style: t(14, c: warn)),
                  const SizedBox(height: 5),
                  Text('• Kết quả là điểm thô (số câu đúng), không quy đổi sang thang TOEIC chính thức.', style: t(14, c: warn)),
                ]), color: warnBg, line: null),
              ]),
            ),
            Padding(
              padding: const EdgeInsets.all(20),
              child: Btn(_starting ? 'Đang bắt đầu...' : 'Bắt đầu làm bài', _starting ? null : _start),
            ),
          ]),
        ),
      );
}

class ExamPage extends StatefulWidget {
  final AttemptInfo attempt;
  const ExamPage({super.key, required this.attempt});

  @override
  State<ExamPage> createState() => _ExamPageState();
}

class _ExamPageState extends State<ExamPage> {
  late Future<List<AttemptQuestion>> _questions;
  final Map<int, int?> _selected = {};
  List<AttemptQuestion> _loaded = [];
  final Map<int, Future<String?>> _hintRequests = {};
  int _index = 0;
  int _remaining = 0;
  int? _savingQuestionId;
  bool _submitting = false;
  bool _warned = false;
  Timer? _timer;

  @override
  void initState() {
    super.initState();
    _questions = ApiService().getQuestions(widget.attempt.id).then((l) { _loaded = l; return l; });
    _remaining = _secondsRemaining;
    _timer = Timer.periodic(const Duration(seconds: 1), (_) => _tick());
  }

  int get _secondsRemaining {
    final seconds = widget.attempt.deadlineAt.difference(DateTime.now()).inSeconds;
    return seconds < 0 ? 0 : seconds;
  }

  void _tick() {
    if (!mounted || _submitting) return;
    final remaining = _secondsRemaining;
    setState(() => _remaining = remaining);
    if (remaining == 60 && !_warned) {
      _warned = true;
      showDialog<void>(
        context: context,
        builder: (context) => AlertDialog(
          title: const Text('Sắp hết giờ'),
          content: const Text('Còn khoảng một phút. Hệ thống sẽ tự nộp bài khi đến hạn.'),
          actions: [TextButton(onPressed: () => Navigator.pop(context), child: const Text('Tiếp tục'))],
        ),
      );
    }
    if (remaining == 0) _submit(auto: true);
  }

  @override
  void dispose() {
    _timer?.cancel();
    super.dispose();
  }

  Future<String?> _loadHint(int questionId) => _hintRequests.putIfAbsent(questionId, () async {
        try {
          return await ApiService().getHint(widget.attempt.id, questionId);
        } catch (_) {
          _hintRequests.remove(questionId);
          rethrow;
        }
      });

  Future<void> _showHint(AttemptQuestion question) async {
    await showModalBottomSheet<void>(
      context: context,
      backgroundColor: Colors.white,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(borderRadius: BorderRadius.vertical(top: Radius.circular(24))),
      builder: (context) => SafeArea(
        child: Padding(
          padding: const EdgeInsets.all(20),
          child: FutureBuilder<String?>(
            future: _loadHint(question.questionId),
            builder: (context, snapshot) {
              if (snapshot.connectionState != ConnectionState.done) {
                return const SizedBox(height: 120, child: Center(child: CircularProgressIndicator()));
              }
              if (snapshot.hasError) {
                return Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.start, children: [
                  Text('Không tải được gợi ý', style: t(20, w: FontWeight.w800)),
                  const SizedBox(height: 8),
                  Text(snapshot.error.toString(), style: t(14, c: muted)),
                ]);
              }
              return Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.start, children: [
                const Eyebrow('Hỗ trợ câu hỏi'),
                const SizedBox(height: 6),
                Text('Gợi ý', style: t(24, w: FontWeight.w800)),
                const SizedBox(height: 12),
                Box(Text(snapshot.data ?? 'Chưa có gợi ý cho câu hỏi này.', style: t(15, c: snapshot.data == null ? muted : navy, h: 1.45)), color: canvas),
                const SizedBox(height: 12),
                Btn('Đóng', () => Navigator.pop(context), primary: false),
              ]);
            },
          ),
        ),
      ),
    );
  }

  int? _sel(AttemptQuestion q) =>
      _selected.containsKey(q.questionId) ? _selected[q.questionId] : q.selectedOptionId;

  Future<void> _save(AttemptQuestion question, AttemptOption option) async {
    if (_savingQuestionId != null) return;
    setState(() => _savingQuestionId = question.questionId);
    try {
      // bấm lại đáp án đang chọn = hủy lựa chọn
      final next = _sel(question) == option.optionId ? null : option.optionId;
      await ApiService().saveAnswer(widget.attempt.id, question.questionId, next);
      if (mounted) setState(() => _selected[question.questionId] = next);
    } catch (error) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(error.toString())));
    } finally {
      if (mounted) setState(() => _savingQuestionId = null);
    }
  }

  Future<void> _confirmSubmit() async {
    final confirm = await showDialog<bool>(
      context: context,
      builder: (context) => AlertDialog(
        title: const Text('Nộp bài?'),
        content: Text(() {
          final left = _loaded.where((q) => _sel(q) == null).length;
          return (left > 0 ? 'Bạn còn $left câu chưa làm. ' : 'Bạn đã làm hết các câu. ') +
              'Bạn sẽ không thể thay đổi câu trả lời sau khi nộp.';
        }()),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Tiếp tục làm')),
          FilledButton(onPressed: () => Navigator.pop(context, true), child: const Text('Nộp bài')),
        ],
      ),
    );
    if (confirm == true) await _submit(auto: false);
  }

  Future<void> _submit({required bool auto}) async {
    if (_submitting) return;
    setState(() => _submitting = true);
    _timer?.cancel();
    try {
      final result = await ApiService().submit(widget.attempt.id);
      if (!mounted) return;
      await Navigator.pushReplacement(
        context,
        MaterialPageRoute(builder: (_) => ResultPage(result: result, examTitle: widget.attempt.examTitle)),
      );
    } catch (error) {
      if (!mounted) return;
      setState(() => _submitting = false);
      _timer = Timer.periodic(const Duration(seconds: 1), (_) => _tick());
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(auto ? 'Tự nộp chưa thành công. Đang chờ kết nối: $error' : error.toString())),
      );
    }
  }

  Future<void> _openQuestionPicker(List<AttemptQuestion> questions) async {
    final selectedIndex = await showModalBottomSheet<int>(
      context: context,
      isScrollControlled: true,
      builder: (context) => SafeArea(
        child: Padding(
          padding: const EdgeInsets.all(20),
          child: Wrap(spacing: 8, runSpacing: 8, children: [
            for (var i = 0; i < questions.length; i++)
              SizedBox(
                width: 48,
                height: 44,
                child: OutlinedButton(
                  onPressed: () => Navigator.pop(context, i),
                  style: OutlinedButton.styleFrom(
                    backgroundColor: i == _index
                        ? navy
                        : _sel(questions[i]) != null
                            ? selected
                            : Colors.white,
                    foregroundColor: i == _index ? Colors.white : action,
                  ),
                  child: Text('${questions[i].questionNumber}'),
                ),
              ),
          ]),
        ),
      ),
    );
    if (selectedIndex != null && mounted) setState(() => _index = selectedIndex);
  }

  @override
  Widget build(BuildContext context) => PopScope(
        canPop: false,
        child: Scaffold(
          body: SafeArea(
            child: FutureBuilder<List<AttemptQuestion>>(
              future: _questions,
              builder: (context, snapshot) {
                if (snapshot.connectionState != ConnectionState.done) return const Center(child: CircularProgressIndicator());
                if (snapshot.hasError) {
                  return Center(
                    child: Padding(
                      padding: const EdgeInsets.all(24),
                      child: Column(mainAxisSize: MainAxisSize.min, children: [
                        Text('Không tải được bài làm', style: t(20, w: FontWeight.w800)),
                        const SizedBox(height: 8),
                        Text(snapshot.error.toString(), textAlign: TextAlign.center, style: t(14, c: muted)),
                      ]),
                    ),
                  );
                }
                final questions = snapshot.data ?? const <AttemptQuestion>[];
                if (questions.isEmpty) return const Center(child: Text('Ca thi chưa có câu hỏi.'));
                if (_index >= questions.length) _index = questions.length - 1;
                final question = questions[_index];
                final selectedOption = _sel(question);
                return Column(children: [
                  Container(
                    color: Colors.white,
                    padding: const EdgeInsets.fromLTRB(16, 10, 16, 10),
                    child: Row(children: [
                      Expanded(
                        child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                          const Eyebrow('Đang làm bài'),
                          Text(widget.attempt.examTitle, maxLines: 1, overflow: TextOverflow.ellipsis, style: t(15, w: FontWeight.w800)),
                        ]),
                      ),
                      Text(mmss(_remaining), style: t(18, w: FontWeight.w800, c: _remaining <= 60 ? danger : action)),
                      const SizedBox(width: 8),
                      IconTile(Icons.grid_view, onTap: () => _openQuestionPicker(questions), size: 44),
                    ]),
                  ),
                  Expanded(
                    child: ListView(
                      padding: const EdgeInsets.all(20),
                      children: [
                        Row(children: [
                          Pill('PART ${question.partNumber}'),
                          const SizedBox(width: 10),
                          Text('Câu ${question.questionNumber} · ${_index + 1}/${questions.length}', style: t(14, c: muted)),
                        ]),
                        if (question.passageText != null && question.passageText!.isNotEmpty) ...[
                          const SizedBox(height: 14),
                          Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                            if (question.passageTitle != null) Text(question.passageTitle!, style: t(17, w: FontWeight.w800)),
                            const SizedBox(height: 8),
                            Text(question.passageText!, style: t(15, h: 1.45)),
                          ]), color: Colors.white),
                        ],
                        const SizedBox(height: 14),
                        Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                          Text(question.text, style: t(20, w: FontWeight.w800, h: 1.3)),
                          const SizedBox(height: 8),
                          TextButton.icon(
                            onPressed: () => _showHint(question),
                            icon: const Icon(Icons.lightbulb_outline),
                            label: const Text('Gợi ý'),
                          ),
                        ])),
                        const SizedBox(height: 12),
                        for (final option in question.options)
                          Padding(
                            padding: const EdgeInsets.only(bottom: 10),
                            child: InkWell(
                              onTap: _savingQuestionId == null && !_submitting ? () => _save(question, option) : null,
                              borderRadius: BorderRadius.circular(14),
                              child: Box(Row(children: [
                                Container(
                                  width: 32,
                                  height: 32,
                                  alignment: Alignment.center,
                                  decoration: BoxDecoration(
                                    color: selectedOption == option.optionId ? action : selected,
                                    borderRadius: BorderRadius.circular(8),
                                  ),
                                  child: Text(option.displayLabel, style: t(13, w: FontWeight.w800, c: selectedOption == option.optionId ? Colors.white : action)),
                                ),
                                const SizedBox(width: 12),
                                Expanded(child: Text(option.content, style: t(16, w: selectedOption == option.optionId ? FontWeight.w700 : FontWeight.w500))),
                                if (_savingQuestionId == question.questionId) const SizedBox(width: 18, height: 18, child: CircularProgressIndicator(strokeWidth: 2)),
                              ]), color: selectedOption == option.optionId ? selected : Colors.white, line: selectedOption == option.optionId ? action : border, pad: const EdgeInsets.all(12), radius: 14),
                            ),
                          ),
                        Text(
                          _savingQuestionId == question.questionId ? 'Đang lưu đáp án...' : 'Đáp án đã chọn được lưu trên máy chủ.',
                          style: t(13, c: muted),
                        ),
                      ],
                    ),
                  ),
                  Container(
                    color: Colors.white,
                    padding: const EdgeInsets.fromLTRB(16, 10, 16, 12),
                    child: Column(children: [
                      Row(children: [
                        Expanded(child: Btn('‹  Trước', _index > 0 ? () => setState(() => _index--) : null, primary: false)),
                        const SizedBox(width: 8),
                        Expanded(child: Btn('Tiếp  ›', _index + 1 < questions.length ? () => setState(() => _index++) : null, primary: false)),
                      ]),
                      const SizedBox(height: 8),
                      Btn(_submitting ? 'Đang nộp...' : 'Nộp bài', _submitting ? null : _confirmSubmit),
                    ]),
                  ),
                ]);
              },
            ),
          ),
        ),
      );
}

class ResultPage extends StatelessWidget {
  final AttemptResult result;
  final String examTitle;
  const ResultPage({super.key, required this.result, required this.examTitle});

  @override
  Widget build(BuildContext context) => Scaffold(
        body: SafeArea(
          child: ListView(padding: const EdgeInsets.all(20), children: [
            Text('Kết quả bài thi', style: t(28, w: FontWeight.w800)),
            const SizedBox(height: 14),
            Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
              const Eyebrow('Điểm thô từ Backend', color: Color(0xFFAEBEE0)),
              const SizedBox(height: 6),
              Text('${result.rawScore} / ${result.totalQuestions} câu', style: t(28, w: FontWeight.w800, c: Colors.white)),
              const SizedBox(height: 4),
              Text(examTitle, style: t(14, c: const Color(0xFFAEBEE0))),
            ]), color: navy, line: null),
            const SizedBox(height: 8),
            Text(result.demoNotice, style: t(12.5, c: muted, h: 1.4)),
            const SizedBox(height: 14),
            Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
              Text('Tổng kết', style: t(19, w: FontWeight.w800)),
              const SizedBox(height: 12),
              _resultRow('Đã trả lời', '${result.totalAnswered} / ${result.totalQuestions}'),
              _resultRow('Câu đúng', '${result.totalCorrect}'),
              _resultRow('Câu sai', '${result.totalIncorrect}'),
              _resultRow('Bỏ trống', '${result.totalUnanswered}'),
              _resultRow('Trạng thái', result.status),
            ])),
            const SizedBox(height: 20),
            Btn('Về trang chủ', () {
              tab.value = 0;
              Navigator.popUntil(context, (route) => route.isFirst);
            }),
          ]),
        ),
      );

  Widget _resultRow(String label, String value) => Padding(
        padding: const EdgeInsets.symmetric(vertical: 5),
        child: Row(children: [
          Expanded(child: Text(label, style: t(14, c: muted))),
          Text(value, style: t(15, w: FontWeight.w700)),
        ]),
      );
}
