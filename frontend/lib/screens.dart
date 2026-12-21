import 'package:material_ui/material_ui.dart';
import 'app_state.dart';
import 'api_service.dart';
import 'exam.dart';
import 'widgets.dart';

class HomeTab extends StatefulWidget {
  const HomeTab({super.key});
  @override
  State<HomeTab> createState() => _HomeTabState();
}

class _HomeTabState extends State<HomeTab> {
  late Future<List<ApiSession>> _sessions;

  @override
  void initState() {
    super.initState();
    _sessions = ApiService().getAvailableSessions();
  }

  Future<void> _refresh() async {
    setState(() => _sessions = ApiService().getAvailableSessions());
    await _sessions;
  }

  @override
  Widget build(BuildContext context) => RefreshIndicator(
        onRefresh: _refresh,
        child: ListView(
          physics: const AlwaysScrollableScrollPhysics(),
          padding: const EdgeInsets.all(20),
          children: [
            Row(children: [
              const Avatar(size: 52),
              const SizedBox(width: 12),
              Expanded(child: ValueListenableBuilder<String>(valueListenable: signedInUser, builder: (_, name, _) => Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                    Text('Xin chào,', style: t(14, c: muted)),
                    Text(name.isEmpty ? 'Sinh viên' : name, style: t(20, w: FontWeight.w800)),
                  ]))),
            ]),
            const SizedBox(height: 18),
            Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
              const Eyebrow('Cổng thi TOEIC Reading', color: Color(0xFFAEBEE0)),
              const SizedBox(height: 8),
              Text('Các kỳ thi được mở cho bạn', style: t(23, w: FontWeight.w800, c: Colors.white)),
              const SizedBox(height: 8),
              Text('Thông tin được tải trực tiếp từ máy chủ.', style: t(14, c: const Color(0xFFAEBEE0))),
            ]), color: navy, line: null),
            const SizedBox(height: 20),
            Text('Ca thi đang mở', style: t(21, w: FontWeight.w800)),
            const SizedBox(height: 10),
            FutureBuilder<List<ApiSession>>(
              future: _sessions,
              builder: (context, snapshot) {
                if (snapshot.connectionState != ConnectionState.done) {
                  return const Padding(padding: EdgeInsets.all(28), child: Center(child: CircularProgressIndicator()));
                }
                if (snapshot.hasError) return _LoadError(message: snapshot.error.toString(), onRetry: _refresh);
                final sessions = snapshot.data ?? const <ApiSession>[];
                if (sessions.isEmpty) {
                  return const Box(Text('Hiện chưa có ca thi nào đang mở cho tài khoản này.'));
                }
                return Column(children: [
                  for (final session in sessions)
                    Padding(
                      padding: const EdgeInsets.only(bottom: 12),
                      child: _SessionCard(session: session, onTap: () => openSession(context, session)),
                    ),
                ]);
              },
            ),
          ],
        ),
      );
}

class ExamsTab extends StatefulWidget {
  const ExamsTab({super.key});
  @override
  State<ExamsTab> createState() => _ExamsTabState();
}

class _ExamsTabState extends State<ExamsTab> {
  late Future<List<ApiSession>> _sessions;
  String _keyword = '';

  @override
  void initState() {
    super.initState();
    _sessions = ApiService().getAvailableSessions();
  }

  Future<void> _refresh() async {
    setState(() => _sessions = ApiService().getAvailableSessions());
    await _sessions;
  }

  @override
  Widget build(BuildContext context) => Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
        Container(
          width: double.infinity,
          color: Colors.white,
          padding: const EdgeInsets.fromLTRB(20, 16, 20, 14),
          child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
            Text('Ca thi', style: t(28, w: FontWeight.w800)),
            Text('Các ca đang mở từ hệ thống thi.', style: t(14.5, c: muted)),
          ]),
        ),
        Padding(
          padding: const EdgeInsets.fromLTRB(20, 14, 20, 4),
          child: TextField(
            onChanged: (value) => setState(() => _keyword = value.trim().toLowerCase()),
            decoration: InputDecoration(
              hintText: 'Tìm ca thi hoặc đề thi',
              prefixIcon: const Icon(Icons.search, color: muted),
              filled: true,
              fillColor: Colors.white,
              border: OutlineInputBorder(borderRadius: BorderRadius.circular(12), borderSide: const BorderSide(color: border)),
            ),
          ),
        ),
        Expanded(
          child: RefreshIndicator(
            onRefresh: _refresh,
            child: FutureBuilder<List<ApiSession>>(
              future: _sessions,
              builder: (context, snapshot) {
                if (snapshot.connectionState != ConnectionState.done) {
                  return const Center(child: CircularProgressIndicator());
                }
                if (snapshot.hasError) return _LoadError(message: snapshot.error.toString(), onRetry: _refresh);
                final sessions = (snapshot.data ?? const <ApiSession>[])
                    .where((session) => '${session.name} ${session.examTitle}'.toLowerCase().contains(_keyword))
                    .toList();
                if (sessions.isEmpty) {
                  return ListView(children: const [SizedBox(height: 120), Center(child: Text('Không có ca thi phù hợp.'))]);
                }
                return ListView.builder(
                  padding: const EdgeInsets.all(20),
                  itemCount: sessions.length,
                  itemBuilder: (context, index) => Padding(
                    padding: const EdgeInsets.only(bottom: 12),
                    child: _SessionCard(session: sessions[index], onTap: () => openSession(context, sessions[index])),
                  ),
                );
              },
            ),
          ),
        ),
      ]);
}

class _SessionCard extends StatelessWidget {
  final ApiSession session;
  final VoidCallback onTap;
  const _SessionCard({required this.session, required this.onTap});

  @override
  Widget build(BuildContext context) => InkWell(
        onTap: onTap,
        borderRadius: BorderRadius.circular(16),
        child: Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
          Row(children: [
            Expanded(child: Eyebrow(session.name)),
            const Pill('Đang mở', bg: successBg, fg: success),
          ]),
          const SizedBox(height: 8),
          Text(session.examTitle, style: t(19, w: FontWeight.w800)),
          const SizedBox(height: 6),
          Text('${session.totalQuestions} câu · ${session.durationMinutes} phút', style: t(14, c: muted)),
          const SizedBox(height: 4),
          Text('Đóng lúc ${session.endAt.toLocal()}', style: t(12.5, c: muted)),
          const SizedBox(height: 12),
          Btn('Xem hướng dẫn', onTap, primary: false),
        ])),
      );
}

void openSession(BuildContext context, ApiSession session) {
  Navigator.push(context, MaterialPageRoute(builder: (_) => ExamDetail(session: session)));
}

class HistoryTab extends StatefulWidget {
  const HistoryTab({super.key});
  @override
  State<HistoryTab> createState() => _HistoryTabState();
}

class _HistoryTabState extends State<HistoryTab> {
  late Future<List<AttemptHistory>> _attempts;

  @override
  void initState() {
    super.initState();
    _attempts = ApiService().getMyAttempts();
  }

  Future<void> _refresh() async {
    setState(() => _attempts = ApiService().getMyAttempts());
    await _attempts;
  }

  @override
  Widget build(BuildContext context) => Column(children: [
        Container(
          width: double.infinity,
          color: Colors.white,
          padding: const EdgeInsets.fromLTRB(20, 16, 20, 14),
          child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
            Text('Lịch sử thi', style: t(28, w: FontWeight.w800)),
            Text('Lượt thi và kết quả do Backend lưu.', style: t(14.5, c: muted)),
          ]),
        ),
        Expanded(
          child: RefreshIndicator(
            onRefresh: _refresh,
            child: FutureBuilder<List<AttemptHistory>>(
              future: _attempts,
              builder: (context, snapshot) {
                if (snapshot.connectionState != ConnectionState.done) return const Center(child: CircularProgressIndicator());
                if (snapshot.hasError) return _LoadError(message: snapshot.error.toString(), onRetry: _refresh);
                final attempts = snapshot.data ?? const <AttemptHistory>[];
                if (attempts.isEmpty) {
                  return ListView(children: const [SizedBox(height: 120), Center(child: Text('Chưa có lượt thi.'))]);
                }
                return ListView(
                  padding: const EdgeInsets.all(20),
                  children: [
                    for (final attempt in attempts)
                      Padding(
                        padding: const EdgeInsets.only(bottom: 12),
                        child: Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                          Row(children: [
                            Expanded(child: Text(attempt.sessionName, style: t(16, w: FontWeight.w800))),
                            Pill(attempt.status == 'InProgress' ? 'Đang làm' : attempt.status),
                          ]),
                          const SizedBox(height: 6),
                          Text(attempt.examTitle, style: t(14, c: muted)),
                          const SizedBox(height: 4),
                          if (attempt.status == 'InProgress')
                            Btn('Tiếp tục làm bài', () => Navigator.push(context, MaterialPageRoute(builder: (_) => _resumeAttempt(attempt))))
                          else ...[
                            Text('Điểm thô: ${attempt.rawScore} / ${attempt.totalQuestions} câu', style: t(14, w: FontWeight.w700)),
                            const SizedBox(height: 10),
                            Btn('Xem kết quả', () async {
                              try {
                                final result = await ApiService().getResult(attempt.attemptId);
                                if (context.mounted) {
                                  Navigator.push(context, MaterialPageRoute(builder: (_) => ResultPage(result: result, examTitle: attempt.examTitle)));
                                }
                              } catch (error) {
                                if (context.mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(error.toString())));
                              }
                            }, primary: false),
                          ],
                        ])),
                      ),
                  ],
                );
              },
            ),
          ),
        ),
      ]);

  Widget _resumeAttempt(AttemptHistory history) => FutureBuilder<AttemptInfo>(
        future: ApiService().getAttempt(history.attemptId),
        builder: (context, snapshot) {
          if (snapshot.hasError) return Scaffold(body: Center(child: Text(snapshot.error.toString())));
          if (!snapshot.hasData) return const Scaffold(body: Center(child: CircularProgressIndicator()));
          return ExamPage(attempt: snapshot.data!);
        },
      );
}

class _LoadError extends StatelessWidget {
  final String message;
  final Future<void> Function() onRetry;
  const _LoadError({required this.message, required this.onRetry});

  @override
  Widget build(BuildContext context) => ListView(
        padding: const EdgeInsets.all(20),
        children: [
          const SizedBox(height: 60),
          const Icon(Icons.cloud_off_outlined, size: 44, color: danger),
          const SizedBox(height: 12),
          Text('Không tải được dữ liệu từ máy chủ.', textAlign: TextAlign.center, style: t(16, w: FontWeight.w700)),
          const SizedBox(height: 8),
          Text(message, textAlign: TextAlign.center, style: t(13, c: muted)),
          const SizedBox(height: 16),
          Btn('Thử lại', onRetry),
        ],
      );
}
