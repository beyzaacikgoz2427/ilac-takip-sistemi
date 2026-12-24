import 'package:flutter/material.dart';
import 'screens/ilac_listele_ekrani.dart';

void main() {
  runApp(const IlacTakipUygulamasi());
}

class IlacTakipUygulamasi extends StatelessWidget {
  const IlacTakipUygulamasi({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'İlaç Takip',
      debugShowCheckedModeBanner: false,
      theme: ThemeData(
        colorScheme: ColorScheme.fromSeed(seedColor: Colors.teal),
        useMaterial3: true,
      ),
      home: const IlacListeEkrani(),
    );
  }
}
