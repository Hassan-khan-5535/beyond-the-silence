import 'dart:convert';
import 'dart:io';

import '../models/campaign_contract.dart';

class BridgeLocalStore {
  BridgeLocalStore(this._directory);

  final Future<Directory> Function() _directory;

  Future<Settings> readSettings() async =>
      await _read('settings.json', Settings.decode) ?? const Settings();

  Future<void> saveSettings(Settings settings) =>
      _replace('settings.json', settings.toJson());

  Future<ProgressSummary?> readCachedSummary() =>
      _read('progress-cache.json', ProgressSummary.decode);

  Future<void> cacheUnitySummary(ProgressSummary summary) =>
      _replace('progress-cache.json', summary.toJson());

  Future<T?> _read<T>(String name, T Function(Object?) decode) async {
    try {
      final directory = await _directory();
      final file = File('${directory.path}/$name');
      if (await file.length() > 4096) return null;
      return decode(jsonDecode(await file.readAsString()));
    } on FileSystemException {
      return null;
    } on FormatException {
      return null;
    }
  }

  Future<void> _replace(String name, Map<String, Object?> value) async {
    final directory = await _directory();
    await directory.create(recursive: true);
    final staging = await directory.createTemp('write-');
    final file = File('${staging.path}/$name');
    try {
      await file.writeAsString(jsonEncode(value), flush: true);
      await file.rename('${directory.path}/$name');
    } finally {
      if (await file.exists()) await file.delete();
      await staging.delete();
    }
  }
}
