import 'dart:convert';
import 'package:http/http.dart' as http;
import '../api_config.dart';
import '../models/ilac_modeli.dart';

class IlacServisi {
  Future<List<IlacModeli>> ilaclariGetir() async {
    final uri = Uri.parse('${ApiConfig.baseUrl}/api/Ilac/liste');
    final response = await http.get(uri).timeout(const Duration(seconds: 15));

    if (response.statusCode != 200) {
      throw Exception('İlaç listesi alınamadı (HTTP ${response.statusCode})');
    }

    final List<dynamic> decoded = jsonDecode(response.body) as List<dynamic>;
    return decoded
        .map((item) => IlacModeli.fromJson(item as Map<String, dynamic>))
        .toList();
  }
}
