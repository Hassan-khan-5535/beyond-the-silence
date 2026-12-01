import 'dart:convert';

import 'campaign_contract.dart';

enum BridgeType {
  ready,
  ack,
  error,
  startGame,
  applySettings,
  gameStarted,
  progressUpdated,
  chapterCompleted,
  playerDied,
  returnToMenu,
}

class BridgeMessage {
  BridgeMessage(this.requestId, this.type, Map<String, Object?> payload)
    : payload = Map.unmodifiable(payload),
      settings =
          type == BridgeType.applySettings && payload.containsKey('settings')
          ? Settings.decode(payload['settings'])
          : null,
      progressSummary =
          type == BridgeType.ready && payload.containsKey('progressSummary')
          ? ProgressSummary.decode(payload['progressSummary'])
          : null {
    if (settings != null &&
        settings!.audioEnabled != (payload['audio'] == 'on')) {
      throw const FormatException('Conflicting audio settings');
    }
  }

  static const version = 1;
  static const maxCharacters = 4096;
  static final _idPattern = RegExp(r'^[A-Za-z0-9_-]{1,64}$');

  final String requestId;
  final BridgeType type;
  final Map<String, Object?> payload;
  final Settings? settings;
  final ProgressSummary? progressSummary;

  static BridgeMessage decode(String wire) {
    if (wire.length > maxCharacters) {
      throw const FormatException('Message too large');
    }
    final decoded = jsonDecode(wire);
    if (decoded is! Map<String, dynamic> ||
        decoded['version'] is! int ||
        decoded['version'] != version) {
      throw const FormatException('Invalid message version');
    }
    final id = decoded['requestId'];
    final payload = decoded['payload'];
    if (id is! String ||
        _idPattern.stringMatch(id) != id ||
        payload is! Map<String, dynamic>) {
      throw const FormatException('Invalid request ID or payload');
    }
    final type = BridgeType.values
        .where((value) => value.name == decoded['type'])
        .firstOrNull;
    if (type == null || !_validPayload(type, payload)) {
      throw const FormatException('Invalid message type or payload');
    }
    return BridgeMessage(id, type, payload);
  }

  static bool _validPayload(BridgeType type, Map<String, Object?> data) {
    final scene = data['scene'] == 'Sandbox';
    final percent = data['percent'];
    final message = data['message'];
    return switch (type) {
      BridgeType.ready ||
      BridgeType.gameStarted ||
      BridgeType.chapterCompleted => scene,
      BridgeType.progressUpdated =>
        scene && percent is int && percent >= 0 && percent <= 100,
      BridgeType.playerDied => scene && data['reason'] == 'mock',
      BridgeType.returnToMenu => const [
        'back',
        'button',
      ].contains(data['reason']),
      BridgeType.error =>
        data['code'] is String && (data['code']! as String).isNotEmpty,
      BridgeType.ack => true,
      BridgeType.applySettings => const ['on', 'off'].contains(data['audio']),
      BridgeType.startGame =>
        scene &&
            message is String &&
            message.trim().isNotEmpty &&
            message.length <= 120 &&
            const ['none', 'complete', 'die'].contains(data['outcome']),
    };
  }
}
