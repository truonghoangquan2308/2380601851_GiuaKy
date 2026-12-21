import 'package:flutter_test/flutter_test.dart';
import 'package:toeic_student/data.dart';

void main() {
  test('sample questions have valid correct index', () {
    for (final q in sample) {
      expect(q.correct, inInclusiveRange(0, q.options.length - 1));
    }
    expect(byNo(31)?.part, 6);
    expect(byNo(3), isNull);
  });
}
