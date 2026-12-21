import 'package:material_ui/material_ui.dart';
import 'app_state.dart';
import 'api_service.dart';
import 'screens.dart';
import 'widgets.dart';

void main() => runApp(MaterialApp(title: 'TOEIC Reading', debugShowCheckedModeBanner: false, theme: buildTheme(), home: const Splash()));

class Splash extends StatelessWidget {
  const Splash({super.key});
  @override
  Widget build(BuildContext c) => Scaffold(
        backgroundColor: navy,
        body: SafeArea(
          child: Padding(
            padding: const EdgeInsets.all(24),
            child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
              const Brand(dark: true),
              const Spacer(),
              const Center(child: BookArt(size: 300)),
              const SizedBox(height: 24),
              const Eyebrow('01 / Không gian học tập', color: Color(0xFFAEBEE0)),
              const SizedBox(height: 8),
              Text('TOEIC\nReading', style: t(44, w: FontWeight.w800, c: Colors.white, h: 1.05)),
              const SizedBox(height: 12),
              Text('Luyện đọc, làm bài và theo dõi tiến độ học tập của bạn.', style: t(16, c: const Color(0xFFAEBEE0), h: 1.4)),
              const Spacer(),
              Btn('Bắt đầu', () => Navigator.pushReplacement(c, MaterialPageRoute(builder: (_) => const Login()))),
            ]),
          ),
        ),
      );
}

class Brand extends StatelessWidget {
  final bool dark;
  const Brand({super.key, this.dark = false});
  @override
  Widget build(BuildContext c) => Row(children: [
        Container(width: 40, height: 40, decoration: BoxDecoration(color: action, borderRadius: BorderRadius.circular(10)), child: const Icon(Icons.menu_book_outlined, color: Colors.white, size: 22)),
        const SizedBox(width: 12),
        Text('TOEIC Reading', style: t(17, w: FontWeight.w700, c: dark ? Colors.white : navy)),
      ]);
}

/// Hình minh họa sách (thay cho illustration của Figma).
class BookArt extends StatelessWidget {
  final double size;
  const BookArt({super.key, required this.size});
  @override
  Widget build(BuildContext c) => Container(
        width: size,
        height: size * .8,
        decoration: BoxDecoration(color: const Color(0xFF1A2C55), borderRadius: BorderRadius.circular(size * .07)),
        child: Stack(alignment: Alignment.center, children: [
          Container(width: size * .5, height: size * .5, decoration: const BoxDecoration(color: Color(0xFF2F5FE8), shape: BoxShape.circle)),
          Icon(Icons.auto_stories, size: size * .55, color: const Color(0xFFFFF6E3)),
          Positioned(left: size * .1, top: size * .12, child: Icon(Icons.auto_awesome, color: const Color(0xFFAEBEE0), size: size * .1)),
          Positioned(right: size * .16, top: size * .1, child: Icon(Icons.description, color: const Color(0xFFD7E1FA), size: size * .14)),
        ]),
      );
}

class Login extends StatefulWidget {
  const Login({super.key});
  @override
  State<Login> createState() => _LoginState();
}

class _LoginState extends State<Login> {
  final email = TextEditingController(), pass = TextEditingController();
  bool hide = true, error = false, submitting = false;
  String errorMessage = 'Thông tin đăng nhập chưa đúng. Vui lòng thử lại.';

  Future<void> submit() async {
    if (email.text.trim().isEmpty || pass.text.isEmpty) {
      setState(() {
        error = true;
        errorMessage = 'Vui lòng nhập tài khoản và mật khẩu.';
      });
      return;
    }
    setState(() {
      error = false;
      submitting = true;
    });
    try {
      await ApiService().authenticate(email.text.trim(), pass.text);
      if (!mounted) return;
      signedInUser.value = email.text.trim();
      tab.value = 0;
      Navigator.pushReplacement(context, MaterialPageRoute(builder: (_) => const Shell()));
    } catch (exception) {
      if (!mounted) return;
      setState(() {
        error = true;
        errorMessage = exception.toString();
      });
    } finally {
      if (mounted) setState(() => submitting = false);
    }
  }

  Widget field(String label, TextEditingController ctl, IconData icon, String hint, {bool secret = false}) => Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
        Text(label, style: t(14, w: FontWeight.w700)),
        const SizedBox(height: 8),
        TextField(
          controller: ctl,
          obscureText: secret && hide,
          onChanged: (_) => error ? setState(() => error = false) : null,
          decoration: InputDecoration(
            hintText: hint,
            prefixIcon: Icon(icon, size: 20, color: muted),
            suffixIcon: secret ? IconButton(icon: Icon(hide ? Icons.visibility_outlined : Icons.visibility_off_outlined, size: 20, color: muted), onPressed: () => setState(() => hide = !hide)) : null,
            filled: true,
            fillColor: Colors.white,
            border: OutlineInputBorder(borderRadius: BorderRadius.circular(12), borderSide: BorderSide(color: error ? danger : border)),
            enabledBorder: OutlineInputBorder(borderRadius: BorderRadius.circular(12), borderSide: BorderSide(color: error ? danger : border)),
          ),
        ),
      ]);

  @override
  Widget build(BuildContext c) => Scaffold(
        backgroundColor: Colors.white,
        body: SafeArea(
          child: ListView(padding: const EdgeInsets.all(24), children: [
            const Brand(),
            const SizedBox(height: 32),
            const Eyebrow('Cổng sinh viên'),
            const SizedBox(height: 6),
            Text('Đăng nhập', style: t(34, w: FontWeight.w800)),
            const SizedBox(height: 8),
            Text('Đăng nhập bằng tài khoản do nhà trường cấp để tiếp tục.', style: t(16, c: muted, h: 1.4)),
            const SizedBox(height: 24),
            field('Email hoặc mã sinh viên', email, Icons.mail_outline, 'Nhập email hoặc mã sinh viên'),
            const SizedBox(height: 16),
            field('Mật khẩu', pass, Icons.lock_outline, 'Nhập mật khẩu', secret: true),
            if (error) ...[
              const SizedBox(height: 16),
              Box(Text(errorMessage, style: t(14, c: danger, h: 1.4)), color: const Color(0xFFFCE9EB), line: null, pad: const EdgeInsets.all(14), radius: 10),
            ],
            const SizedBox(height: 16),
            Btn(submitting ? 'Đang đăng nhập...' : 'Đăng nhập', submitting ? null : submit),
            const SizedBox(height: 16),
            Text('Đăng nhập xác thực với Web.Host.', style: t(13, c: muted)),
            SizedBox(height: (MediaQuery.of(c).size.height - 640).clamp(40, 400).toDouble()),
            Text('Dành riêng cho sinh viên', style: t(13, c: muted)),
          ]),
        ),
      );
}

class Shell extends StatelessWidget {
  const Shell({super.key});
  static const items = [(Icons.home_outlined, Icons.home, 'Trang chủ'), (Icons.description_outlined, Icons.description, 'Đề thi'), (Icons.schedule, Icons.schedule, 'Lịch sử'), (Icons.person_outline, Icons.person, 'Cá nhân')];

  @override
  Widget build(BuildContext c) => ValueListenableBuilder<int>(
        valueListenable: tab,
        builder: (c, i, _) => Scaffold(
          body: SafeArea(bottom: false, child: IndexedStack(index: i, children: const [HomeTab(), ExamsTab(), HistoryTab(), ProfileTab()])),
          bottomNavigationBar: Container(
            decoration: const BoxDecoration(color: Colors.white, border: Border(top: BorderSide(color: border))),
            child: SafeArea(
              child: Padding(
                padding: const EdgeInsets.symmetric(vertical: 8, horizontal: 8),
                child: Row(children: [
                  for (var n = 0; n < 4; n++)
                    Expanded(
                      child: InkWell(
                        borderRadius: BorderRadius.circular(14),
                        onTap: () => tab.value = n,
                        child: Column(mainAxisSize: MainAxisSize.min, children: [
                          Container(
                            width: 64, height: 36,
                            decoration: BoxDecoration(color: i == n ? selected : null, borderRadius: BorderRadius.circular(12)),
                            child: Icon(i == n ? items[n].$2 : items[n].$1, size: 22, color: i == n ? action : muted),
                          ),
                          const SizedBox(height: 4),
                          Text(items[n].$3, style: t(12, w: i == n ? FontWeight.w700 : FontWeight.w500, c: i == n ? action : muted)),
                        ]),
                      ),
                    ),
                ]),
              ),
            ),
          ),
        ),
      );
}

class ProfileTab extends StatelessWidget {
  const ProfileTab({super.key});
  Widget row(String k, String v) => Padding(padding: const EdgeInsets.only(top: 12), child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [Text(k, style: t(13, c: muted)), const SizedBox(height: 2), Text(v, style: t(16, w: FontWeight.w700))]));
  @override
  Widget build(BuildContext c) => ListView(padding: const EdgeInsets.all(20), children: [
        Text('Hồ sơ cá nhân', style: t(28, w: FontWeight.w800)),
        const SizedBox(height: 16),
        Box(Row(children: [
          const Avatar(size: 64),
          const SizedBox(width: 16),
          Expanded(child: ValueListenableBuilder<String>(valueListenable: signedInUser, builder: (_, account, _) => Column(crossAxisAlignment: CrossAxisAlignment.start, children: [const Eyebrow('Tài khoản đang đăng nhập', color: Color(0xFFAEBEE0)), Text(account, maxLines: 2, overflow: TextOverflow.ellipsis, style: t(18, w: FontWeight.w800, c: Colors.white))]))),
        ]), color: navy, line: null),
        const SizedBox(height: 16),
        Box(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
          Text('Thông tin cá nhân', style: t(20, w: FontWeight.w800)),
          ValueListenableBuilder<String>(valueListenable: signedInUser, builder: (_, account, _) => row('Tài khoản', account)),
          row('Nguồn dữ liệu', 'Web.Host / TOEICDb'),
        ])),
        const SizedBox(height: 16),
        Btn('Đăng xuất', () async {
          await ApiService.logout();
          signedInUser.value = '';
          tab.value = 0;
          if (c.mounted) Navigator.of(c, rootNavigator: true).pushAndRemoveUntil(MaterialPageRoute(builder: (_) => const Login()), (_) => false);
        }, primary: false),
      ]);
}
