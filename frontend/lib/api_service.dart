import 'dart:convert';
import 'dart:io';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:http/http.dart' as http;

class ApiException implements Exception {
  final String message;
  const ApiException(this.message);
  @override
  String toString() => message;
}

class AttemptQuestion {
  final int questionId;
  final int partNumber;
  final int questionNumber;
  final String text;
  final int? passageGroupId;
  final String? passageTitle;
  final String? passageText;
  final int? selectedOptionId;
  final List<AttemptOption> options;

  const AttemptQuestion({
    required this.questionId,
    required this.partNumber,
    required this.questionNumber,
    required this.text,
    required this.passageGroupId,
    required this.passageTitle,
    required this.passageText,
    required this.selectedOptionId,
    required this.options,
  });

  factory AttemptQuestion.fromJson(Map<String, dynamic> json) => AttemptQuestion(
        questionId: (json['questionId'] as num).toInt(),
        partNumber: (json['partNumber'] as num).toInt(),
        questionNumber: (json['questionNumber'] as num).toInt(),
        text: json['text']?.toString() ?? '',
        passageGroupId: json['passageGroupId'] == null ? null : (json['passageGroupId'] as num).toInt(),
        passageTitle: json['passageTitle']?.toString(),
        passageText: json['passageText']?.toString(),
        selectedOptionId: json['selectedOptionId'] == null ? null : (json['selectedOptionId'] as num).toInt(),
        options: ((json['options'] as List<dynamic>? ?? const [])).map((o) {
          final m = o as Map<String, dynamic>;
          return AttemptOption(
            optionId: (m['optionId'] as num).toInt(),
            displayLabel: m['displayLabel'].toString(),
            content: m['content'].toString(),
            displayOrder: (m['displayOrder'] as num).toInt(),
          );
        }).toList(),
      );
}

class AttemptOption {
  final int optionId;
  final String displayLabel;
  final String content;
  final int displayOrder;
  const AttemptOption({
    required this.optionId,
    required this.displayLabel,
    required this.content,
    required this.displayOrder,
  });
}

class ApiSession {
  final int id;
  final String name;
  final String examTitle;
  final int totalQuestions;
  final int durationMinutes;
  final DateTime startAt;
  final DateTime endAt;
  final String status;

  const ApiSession({
    required this.id,
    required this.name,
    required this.examTitle,
    required this.totalQuestions,
    required this.durationMinutes,
    required this.startAt,
    required this.endAt,
    required this.status,
  });

  factory ApiSession.fromJson(Map<String, dynamic> json) => ApiSession(
        id: (json['id'] as num).toInt(),
        name: json['name'].toString(),
        examTitle: json['examTitle'].toString(),
        totalQuestions: (json['totalQuestions'] as num).toInt(),
        durationMinutes: (json['durationMinutes'] as num).toInt(),
        startAt: DateTime.parse(json['startAt'].toString()),
        endAt: DateTime.parse(json['endAt'].toString()),
        status: json['status'].toString(),
      );
}

class AttemptInfo {
  final int id;
  final String examTitle;
  final String status;
  final DateTime startedAt;
  final DateTime deadlineAt;

  const AttemptInfo({
    required this.id,
    required this.examTitle,
    required this.status,
    required this.startedAt,
    required this.deadlineAt,
  });

  factory AttemptInfo.fromJson(Map<String, dynamic> json) => AttemptInfo(
        id: (json['id'] as num).toInt(),
        examTitle: json['examTitle']?.toString() ?? '',
        status: json['status'].toString(),
        startedAt: DateTime.parse(json['startedAt'].toString()).toLocal(),
        deadlineAt: DateTime.parse(json['deadlineAt'].toString()).toLocal(),
      );
}

class AttemptResult {
  final int attemptId;
  final String status;
  final int totalQuestions;
  final int totalAnswered;
  final int totalCorrect;
  final int totalIncorrect;
  final int totalUnanswered;
  final double rawScore;
  final bool isDemo;
  final String demoNotice;

  const AttemptResult({
    required this.attemptId,
    required this.status,
    required this.totalQuestions,
    required this.totalAnswered,
    required this.totalCorrect,
    required this.totalIncorrect,
    required this.totalUnanswered,
    required this.rawScore,
    required this.isDemo,
    required this.demoNotice,
  });

  factory AttemptResult.fromJson(Map<String, dynamic> json) => AttemptResult(
        attemptId: (json['attemptId'] as num).toInt(),
        status: json['status'].toString(),
        totalQuestions: (json['totalQuestions'] as num).toInt(),
        totalAnswered: (json['totalAnswered'] as num).toInt(),
        totalCorrect: (json['totalCorrect'] as num).toInt(),
        totalIncorrect: (json['totalIncorrect'] as num).toInt(),
        totalUnanswered: (json['totalUnanswered'] as num).toInt(),
        rawScore: (json['rawScore'] as num).toDouble(),
        isDemo: json['isDemo'] as bool? ?? false,
        demoNotice: json['demoNotice']?.toString() ?? '',
      );
}

class AttemptHistory {
  final int attemptId;
  final int sessionId;
  final String sessionName;
  final String examTitle;
  final String status;
  final DateTime startedAt;
  final DateTime? submittedAt;
  final int totalQuestions;
  final int totalCorrect;
  final int totalAnswered;
  final double rawScore;

  const AttemptHistory({
    required this.attemptId,
    required this.sessionId,
    required this.sessionName,
    required this.examTitle,
    required this.status,
    required this.startedAt,
    required this.submittedAt,
    required this.totalQuestions,
    required this.totalCorrect,
    required this.totalAnswered,
    required this.rawScore,
  });

  factory AttemptHistory.fromJson(Map<String, dynamic> json) => AttemptHistory(
        attemptId: (json['attemptId'] as num).toInt(),
        sessionId: (json['sessionId'] as num).toInt(),
        sessionName: json['sessionName']?.toString() ?? '',
        examTitle: json['examTitle']?.toString() ?? '',
        status: json['status'].toString(),
        startedAt: DateTime.parse(json['startedAt'].toString()).toLocal(),
        submittedAt: json['submittedAt'] == null ? null : DateTime.parse(json['submittedAt'].toString()).toLocal(),
        totalQuestions: (json['totalQuestions'] as num).toInt(),
        totalCorrect: (json['totalCorrect'] as num).toInt(),
        totalAnswered: (json['totalAnswered'] as num).toInt(),
        rawScore: (json['rawScore'] as num).toDouble(),
      );
}

class ApiService {
  static const baseUrl = String.fromEnvironment(
    'API_BASE_URL',
    defaultValue: 'http://10.0.2.2:5011',
  );
  static const _storage = FlutterSecureStorage();

  static Future<String?> getToken() => _storage.read(key: 'toeic_access_token');
  static Future<void> logout() => _storage.delete(key: 'toeic_access_token');

  Future<void> authenticate(String userNameOrEmailAddress, String password) async {
    final response = await http.post(
      Uri.parse('$baseUrl/api/TokenAuth/Authenticate'),
      headers: const {'Content-Type': 'application/json'},
      body: jsonEncode({
        'userNameOrEmailAddress': userNameOrEmailAddress,
        'password': password,
        'rememberClient': true,
      }),
    );
    if (response.statusCode != 200) {
      throw ApiException('Đăng nhập thất bại (${response.statusCode}).');
    }
    final body = jsonDecode(response.body) as Map<String, dynamic>;
    final result = body['result'] as Map<String, dynamic>?;
    final token = result?['accessToken']?.toString();
    if (token == null || token.isEmpty) {
      throw ApiException('Máy chủ không trả về phiên đăng nhập.');
    }
    await _storage.write(key: 'toeic_access_token', value: token);
  }

  Future<Map<String, String>> get _headers async => {
        'Content-Type': 'application/json',
        'Accept': 'application/json',
        HttpHeaders.authorizationHeader: 'Bearer ${await getToken()}',
      };

  Future<List<ApiSession>> getAvailableSessions() async {
    final response = await http.get(
      Uri.parse('$baseUrl/api/services/app/Attempt/GetAvailableSessions'),
      headers: await _headers,
    );
    if (response.statusCode != 200) throw ApiException(_message(response));
    final body = jsonDecode(response.body) as Map<String, dynamic>;
    final result = body['result'] as List<dynamic>;
    return result.map((item) => ApiSession.fromJson(item as Map<String, dynamic>)).toList();
  }

  Future<AttemptInfo> startAttempt(int sessionId) async {
    final response = await http.post(
      Uri.parse('$baseUrl/api/services/app/Attempt/Start'),
      headers: await _headers,
      body: jsonEncode({'sessionId': sessionId}),
    );
    if (response.statusCode != 200) throw ApiException(_message(response));
    final body = jsonDecode(response.body) as Map<String, dynamic>;
    final result = body['result'] as Map<String, dynamic>;
    return AttemptInfo.fromJson(result);
  }

  Future<AttemptInfo> getAttempt(int attemptId) async {
    final response = await http.get(
      Uri.parse('$baseUrl/api/services/app/Attempt/Get?attemptId=$attemptId'),
      headers: await _headers,
    );
    if (response.statusCode != 200) throw ApiException(_message(response));
    final body = jsonDecode(response.body) as Map<String, dynamic>;
    return AttemptInfo.fromJson(body['result'] as Map<String, dynamic>);
  }

  Future<List<AttemptHistory>> getMyAttempts() async {
    final response = await http.get(
      Uri.parse('$baseUrl/api/services/app/Attempt/GetMyAttempts'),
      headers: await _headers,
    );
    if (response.statusCode != 200) throw ApiException(_message(response));
    final body = jsonDecode(response.body) as Map<String, dynamic>;
    final result = body['result'] as List<dynamic>;
    return result.map((item) => AttemptHistory.fromJson(item as Map<String, dynamic>)).toList();
  }

  Future<List<AttemptQuestion>> getQuestions(int attemptId) async {
    final response = await http.get(
      Uri.parse('$baseUrl/api/services/app/Attempt/GetQuestions?attemptId=$attemptId'),
      headers: await _headers,
    );
    if (response.statusCode != 200) {
      throw ApiException(_message(response));
    }
    final body = jsonDecode(response.body) as Map<String, dynamic>;
    final result = body['result'] as List<dynamic>;
    return result.map((item) => AttemptQuestion.fromJson(item as Map<String, dynamic>)).toList();
  }

  Future<void> saveAnswer(int attemptId, int questionId, int? optionId) async {
    final response = await http.post(
      Uri.parse('$baseUrl/api/services/app/Attempt/SaveAnswer'),
      headers: await _headers,
      body: jsonEncode({
        'attemptId': attemptId,
        'questionId': questionId,
        'optionId': optionId,
      }),
    );
    if (response.statusCode != 200) {
      throw ApiException(_message(response));
    }
  }

  Future<String?> getHint(int attemptId, int questionId) async {
    final response = await http.get(
      Uri.parse('$baseUrl/api/services/app/Attempt/GetHint?attemptId=$attemptId&questionId=$questionId'),
      headers: await _headers,
    );
    if (response.statusCode != 200) {
      throw ApiException(_message(response));
    }
    final body = jsonDecode(response.body) as Map<String, dynamic>;
    final result = body['result'] as Map<String, dynamic>;
    if (result['hasHint'] == false) return null;
    return result['hintText']?.toString();
  }

  Future<AttemptResult> submit(int attemptId) async {
    final response = await http.post(
      Uri.parse('$baseUrl/api/services/app/Attempt/Submit'),
      headers: await _headers,
      body: jsonEncode({'attemptId': attemptId}),
    );
    if (response.statusCode != 200) {
      throw ApiException(_message(response));
    }
    final body = jsonDecode(response.body) as Map<String, dynamic>;
    return AttemptResult.fromJson(body['result'] as Map<String, dynamic>);
  }

  Future<AttemptResult> getResult(int attemptId) async {
    final response = await http.get(
      Uri.parse('$baseUrl/api/services/app/Attempt/GetResult?attemptId=$attemptId'),
      headers: await _headers,
    );
    if (response.statusCode != 200) throw ApiException(_message(response));
    final body = jsonDecode(response.body) as Map<String, dynamic>;
    return AttemptResult.fromJson(body['result'] as Map<String, dynamic>);
  }

  String _message(http.Response response) {
    try {
      final body = jsonDecode(response.body) as Map<String, dynamic>;
      final error = body['error'];
      if (error is Map<String, dynamic>) {
        return error['message']?.toString() ?? 'Yêu cầu thất bại.';
      }
    } catch (_) {}
    return 'Yêu cầu thất bại (${response.statusCode}).';
  }
}
