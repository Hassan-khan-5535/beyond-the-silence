import 'dart:convert';
import 'dart:io';

import 'package:flutter_test/flutter_test.dart';
import 'package:flutter_app/models/bridge_message.dart';
import 'package:flutter_app/models/campaign_contract.dart';
import 'package:flutter_app/services/bridge_local_store.dart';

void main() {
  final fixtures = jsonDecode(
    File('../contracts/campaign-v1-fixtures.json').readAsStringSync(),
  ) as Map<String, dynamic>;
  final cases = (fixtures['cases'] as List).cast<Map<String, dynamic>>();
  for (final fixture in cases) {
    test('${fixture['model']} / ${fixture['name']}', () {
      final wire = fixture['wire'] as String;
      if (fixture['valid'] == false) {
        expect(() => decode(fixture['model'], wire), throwsFormatException);
        return;
      }
      final result = decode(fixture['model'], wire);
      final json = jsonDecode(wire) as Map<String, dynamic>;
      switch (result) {
        case Settings():
          expect(result.toJson(), containsPair('audioEnabled', false));
          expect(result.difficulty, Difficulty.survival);
        case ProgressSummary():
          checkSummary(result, json);
        case BridgeMessage():
          expect(result.requestId, json['requestId']);
          expect(result.type.name, json['type']);
          final payload = json['payload'] as Map<String, dynamic>;
          if (payload.containsKey('progressSummary')) {
            checkSummary(result.progressSummary!, payload['progressSummary']);
          } else {
            expect(result.progressSummary, isNull);
          }
          if (payload.containsKey('settings')) {
            expect(result.settings!.difficulty, Difficulty.survival);
            expect(result.settings!.audioEnabled, isFalse);
          }
      }
    });
  }

  test('local preferences and Unity cache persist independently', () async {
    final root = await Directory.systemTemp.createTemp('campaign-contract-');
    addTearDown(() => root.delete(recursive: true));
    final store = BridgeLocalStore(() async => root);
    expect((await store.readSettings()).difficulty, Difficulty.standard);
    expect(await store.readCachedSummary(), isNull);
    final progress = cases.firstWhere(
      (fixture) => fixture['name'] == 'valid summary',
    );
    final empty = cases.firstWhere(
      (fixture) => fixture['name'] == 'empty summary',
    );
    await store.saveSettings(const Settings(audioEnabled: false));
    await store.cacheUnitySummary(
      decode('progress', progress['wire']) as ProgressSummary,
    );
    final reopened = BridgeLocalStore(() async => root);
    expect((await reopened.readCachedSummary())!.revision, 42);
    await reopened.cacheUnitySummary(
      decode('progress', empty['wire']) as ProgressSummary,
    );
    expect((await reopened.readCachedSummary())!.revision, 0);
    expect((await reopened.readSettings()).audioEnabled, isFalse);
  });
}

Object decode(String model, String wire) => switch (model) {
  'settings' => Settings.decode(jsonDecode(wire)),
  'progress' => ProgressSummary.decode(jsonDecode(wire)),
  'bridge' => BridgeMessage.decode(wire),
  _ => throw StateError('Unknown fixture model $model'),
};

void checkSummary(ProgressSummary summary, Map<String, dynamic> expected) {
  for (final field in [
    'version',
    'revision',
    'completedChapters',
    'lastRunId',
  ]) {
    expect(summary.toJson()[field], expected[field], reason: field);
  }
}
