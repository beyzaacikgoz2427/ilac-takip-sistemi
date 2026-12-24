import 'package:http/http.dart' as http;

class ApiConfig {
  static const String baseUrl = 'http://10.0.2.2:5256';
}

Future<String> testApiBaglantisi(String path) async {
  final normalizedPath = path.startsWith('/') ? path : '/$path';
  final uri = Uri.parse('${ApiConfig.baseUrl}$normalizedPath');
  final response = await http.get(uri).timeout(const Duration(seconds: 5));
  return 'HTTP ${response.statusCode}: ${response.body}';
}
