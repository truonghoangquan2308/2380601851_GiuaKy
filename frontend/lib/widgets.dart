import 'package:material_ui/material_ui.dart';

const navy = Color(0xFF101F3D),
    action = Color(0xFF214FD3),
    selected = Color(0xFFEAF0FF);
const canvas = Color(0xFFF4F7FB),
    border = Color(0xFFDCE4F0),
    muted = Color(0xFF52627C);
const success = Color(0xFF16634D), successBg = Color(0xFFDFF3E9);
const warn = Color(0xFF8A4509),
    warnBg = Color(0xFFFFEFD9),
    danger = Color(0xFFB42336);

ThemeData buildTheme() => ThemeData(
  useMaterial3: true,
  scaffoldBackgroundColor: canvas,
  colorScheme: ColorScheme.fromSeed(seedColor: action, primary: action),
  textTheme: ThemeData.light().textTheme.apply(
    bodyColor: navy,
    displayColor: navy,
  ), // ponytail: font hệ thống; thêm Inter vào assets nếu cần đúng 100%
);

TextStyle t(
  double s, {
  FontWeight w = FontWeight.w400,
  Color c = navy,
  double? h,
}) => TextStyle(fontSize: s, fontWeight: w, color: c, height: h);

class Box extends StatelessWidget {
  final Widget child;
  final Color color;
  final Color? line;
  final EdgeInsets pad;
  final double radius;
  const Box(
    this.child, {
    super.key,
    this.color = Colors.white,
    this.line = border,
    this.pad = const EdgeInsets.all(16),
    this.radius = 16,
  });
  @override
  Widget build(BuildContext c) => Container(
    width: double.infinity,
    padding: pad,
    decoration: BoxDecoration(
      color: color,
      borderRadius: BorderRadius.circular(radius),
      border: line == null ? null : Border.all(color: line!),
    ),
    child: child,
  );
}

class Btn extends StatelessWidget {
  final String label;
  final VoidCallback? onTap;
  final bool primary;
  const Btn(this.label, this.onTap, {super.key, this.primary = true});
  @override
  Widget build(BuildContext c) => SizedBox(
    width: double.infinity,
    height: 48,
    child: Material(
      color: primary ? action : Colors.white,
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(10),
        side: primary ? BorderSide.none : const BorderSide(color: border),
      ),
      child: InkWell(
        borderRadius: BorderRadius.circular(10),
        onTap: onTap,
        child: Center(
          child: Text(
            label,
            style: t(
              15,
              w: FontWeight.w700,
              c: primary
                  ? Colors.white
                  : action.withValues(alpha: onTap == null ? .45 : 1),
            ),
          ),
        ),
      ),
    ),
  );
}

class Pill extends StatelessWidget {
  final String text;
  final Color bg, fg;
  const Pill(this.text, {super.key, this.bg = selected, this.fg = action});
  @override
  Widget build(BuildContext c) => Container(
    padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 5),
    decoration: BoxDecoration(
      color: bg,
      borderRadius: BorderRadius.circular(8),
    ),
    child: Text(
      text,
      style: t(12, w: FontWeight.w700, c: fg),
    ),
  );
}

class IconTile extends StatelessWidget {
  final IconData icon;
  final VoidCallback? onTap;
  final double size;
  const IconTile(this.icon, {super.key, this.onTap, this.size = 48});
  @override
  Widget build(BuildContext c) => Material(
    color: selected,
    borderRadius: BorderRadius.circular(12),
    child: InkWell(
      borderRadius: BorderRadius.circular(12),
      onTap: onTap,
      child: SizedBox(
        width: size,
        height: size,
        child: Icon(icon, color: action, size: 22),
      ),
    ),
  );
}

class Avatar extends StatelessWidget {
  final double size;
  const Avatar({super.key, required this.size});

  @override
  Widget build(BuildContext context) => Container(
    width: size,
    height: size,
    decoration: const BoxDecoration(
      color: Color(0xFFD7E1FA),
      shape: BoxShape.circle,
    ),
    child: Icon(
      Icons.person_outline,
      size: size * .7,
      color: const Color(0xFF3B4A6B),
    ),
  );
}

class Eyebrow extends StatelessWidget {
  final String text;
  final Color color;
  const Eyebrow(this.text, {super.key, this.color = action});
  @override
  Widget build(BuildContext c) => Text(
    text.toUpperCase(),
    style: t(11.5, w: FontWeight.w700, c: color),
  );
}

/// Tiêu đề trang có nút quay lại / đóng (Chi tiết đề, Danh sách câu hỏi, Xem lại).
class PageHead extends StatelessWidget {
  final String title;
  final IconData icon;
  const PageHead(this.title, {super.key, this.icon = Icons.chevron_left});
  @override
  Widget build(BuildContext c) => Row(
    children: [
      IconTile(icon, onTap: () => Navigator.pop(c), size: 46),
      const SizedBox(width: 12),
      Expanded(
        child: Text(title, style: t(26, w: FontWeight.w800)),
      ),
    ],
  );
}

Future<T?> sheet<T>(BuildContext c, Widget Function(BuildContext) b) =>
    showModalBottomSheet<T>(
      context: c,
      backgroundColor: Colors.white,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(28)),
      ),
      builder: (c) => SafeArea(
        child: Padding(
          padding: const EdgeInsets.fromLTRB(20, 12, 20, 12),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Center(
                child: Container(
                  width: 38,
                  height: 4,
                  decoration: BoxDecoration(
                    color: border,
                    borderRadius: BorderRadius.circular(2),
                  ),
                ),
              ),
              const SizedBox(height: 16),
              b(c),
            ],
          ),
        ),
      ),
    );
