class IlacModeli {
  final int ilacId;
  final String ticariAd;
  final String formAdi;
  final String renkAdi;
  final bool otomattanVerilebilir;
  final double? minSicaklik;
  final double? maxSicaklik;

  const IlacModeli({
    required this.ilacId,
    required this.ticariAd,
    required this.formAdi,
    required this.renkAdi,
    required this.otomattanVerilebilir,
    this.minSicaklik,
    this.maxSicaklik,
  });

  factory IlacModeli.fromJson(Map<String, dynamic> json) {
    return IlacModeli(
      ilacId: (json['ilacid'] as num?)?.toInt() ?? 0,
      ticariAd: (json['ticariad'] as String?)?.trim() ?? '',
      formAdi: (json['formadi'] as String?)?.trim() ?? '',
      renkAdi: (json['renkadi'] as String?)?.trim() ?? '',
      otomattanVerilebilir: json['otomattanverilebilir'] as bool? ?? false,
      minSicaklik: (json['minsicaklik'] as num?)?.toDouble(),
      maxSicaklik: (json['maxsicaklik'] as num?)?.toDouble(),
    );
  }

  String get sicaklikEtiketi {
    if (minSicaklik != null && maxSicaklik != null) {
      return '${minSicaklik!.toStringAsFixed(0)}°C – ${maxSicaklik!.toStringAsFixed(0)}°C';
    }
    return 'Sıcaklık bilgisi yok';
  }
}
