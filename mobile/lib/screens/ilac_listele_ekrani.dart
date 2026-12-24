import 'package:flutter/material.dart';
import '../models/ilac_modeli.dart';
import '../services/ilac_servisi.dart';

class IlacListeEkrani extends StatefulWidget {
  const IlacListeEkrani({super.key});

  @override
  State<IlacListeEkrani> createState() => _IlacListeEkraniState();
}

class _IlacListeEkraniState extends State<IlacListeEkrani> {
  final IlacServisi _servisi = IlacServisi();
  final TextEditingController _aramaController = TextEditingController();

  List<IlacModeli> _tumIlaclar = [];
  List<IlacModeli> _filtrelenenIlaclar = [];
  bool _yukleniyor = true;
  String? _hata;

  @override
  void initState() {
    super.initState();
    _yukle();
    _aramaController.addListener(_filtrele);
  }

  Future<void> _yukle() async {
    setState(() {
      _yukleniyor = true;
      _hata = null;
    });

    try {
      final liste = await _servisi.ilaclariGetir();
      if (!mounted) return;
      setState(() {
        _tumIlaclar = liste;
        _filtrelenenIlaclar = liste;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() => _hata = e.toString());
    } finally {
      if (mounted) setState(() => _yukleniyor = false);
    }
  }

  void _filtrele() {
    final q = _aramaController.text.trim().toLowerCase();
    setState(() {
      if (q.isEmpty) {
        _filtrelenenIlaclar = _tumIlaclar;
      } else {
        _filtrelenenIlaclar = _tumIlaclar
            .where((i) =>
                i.ticariAd.toLowerCase().contains(q) ||
                i.formAdi.toLowerCase().contains(q) ||
                i.renkAdi.toLowerCase().contains(q))
            .toList();
      }
    });
  }

  @override
  void dispose() {
    _aramaController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('İlaç Kataloğu'),
        actions: [
          IconButton(onPressed: _yukle, icon: const Icon(Icons.refresh)),
        ],
      ),
      body: Column(
        children: [
          Padding(
            padding: const EdgeInsets.fromLTRB(12, 12, 12, 4),
            child: TextField(
              controller: _aramaController,
              decoration: const InputDecoration(
                prefixIcon: Icon(Icons.search),
                hintText: 'İlaç adı, form veya reçete rengi ara...',
                border: OutlineInputBorder(),
              ),
            ),
          ),
          Expanded(child: _icerik()),
        ],
      ),
    );
  }

  Widget _icerik() {
    if (_yukleniyor) {
      return const Center(child: CircularProgressIndicator());
    }
    if (_hata != null) {
      return Center(
        child: Padding(
          padding: const EdgeInsets.all(16),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(_hata!, textAlign: TextAlign.center),
              const SizedBox(height: 12),
              ElevatedButton(onPressed: _yukle, child: const Text('Tekrar Dene')),
            ],
          ),
        ),
      );
    }
    if (_filtrelenenIlaclar.isEmpty) {
      return const Center(child: Text('Eşleşen ilaç bulunamadı.'));
    }

    return RefreshIndicator(
      onRefresh: _yukle,
      child: ListView.builder(
        padding: const EdgeInsets.all(12),
        itemCount: _filtrelenenIlaclar.length,
        itemBuilder: (context, index) {
          final ilac = _filtrelenenIlaclar[index];
          return Card(
            margin: const EdgeInsets.only(bottom: 10),
            child: ListTile(
              title: Text(
                ilac.ticariAd,
                style: const TextStyle(fontWeight: FontWeight.w600),
              ),
              subtitle: Text(
                '${ilac.formAdi} • Reçete: ${ilac.renkAdi} • ${ilac.sicaklikEtiketi}',
              ),
              trailing: Chip(
                label: Text(ilac.otomattanVerilebilir ? 'Otomat OK' : 'Eczane'),
              ),
            ),
          );
        },
      ),
    );
  }
}
