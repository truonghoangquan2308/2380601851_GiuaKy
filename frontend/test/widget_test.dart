import 'package:flutter_test/flutter_test.dart';
import 'package:toeic_student/api_service.dart';

void main() {
  test(
    'attempt question parsing preserves server option order and saved answer',
    () {
      final question = AttemptQuestion.fromJson({
        'questionId': 7,
        'partNumber': 5,
        'questionNumber': 1,
        'text': 'Question text',
        'selectedOptionId': 42,
        'options': [
          {
            'optionId': 42,
            'displayLabel': 'A',
            'displayOrder': 1,
            'content': 'First',
          },
          {
            'optionId': 31,
            'displayLabel': 'B',
            'displayOrder': 2,
            'content': 'Second',
          },
        ],
      });

      expect(question.selectedOptionId, 42);
      expect(question.options.map((option) => option.optionId), [42, 31]);
      expect(question.options.map((option) => option.displayLabel), ['A', 'B']);
    },
  );
}
