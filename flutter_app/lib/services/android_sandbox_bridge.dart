import 'dart:async';
import 'dart:convert';
import 'dart:io';

import 'package:flutter/foundation.dart';
import 'package:flutter/services.dart';

import '../models/bridge_message.dart';
import '../models/campaign_contract.dart';
import '../models/game_launch_result.dart';
import 'bridge_local_store.dart';
import 'game_bridge.dart';

enum SandboxOutcome { none, complete, die }

class BridgeRejected implements Exception {
  const BridgeRejected(this.code);

  final String code;
}

class AndroidSandboxBridge implements GameBridge {
  AndroidSandboxBridge({
    this.readyTimeout = const Duration(seconds: 50),
    this.replyTimeout = const Duration(seconds: 5),
    this._localStore,
  });

  factory AndroidSandboxBridge.withLocalStorage() => AndroidSandboxBridge(
    localStore: BridgeLocalStore(() async {
      final path = await _channel
          .invokeMethod<String>('storageDirectory')
          .timeout(const Duration(seconds: 5));
      if (path == null || path.isEmpty) {
        throw const FileSystemException('Bridge storage is unavailable');
      }
      return Directory(path);
    }),
  );

  static const _channel = MethodChannel('com.beyondthesilence/sandbox');
  final Duration readyTimeout;
  final Duration replyTimeout;
  final BridgeLocalStore? _localStore;
  final _events = StreamController<BridgeMessage>.broadcast();
  _SandboxSession? _session;
  int _requestNumber = 0;
  ProgressSummary? _cachedSummary;
  bool _summaryIsCurrent = false;

  Stream<BridgeMessage> get events => _events.stream;
  ProgressSummary? get cachedSummary => _cachedSummary;
  bool get summaryIsCurrent => _summaryIsCurrent;

  Future<void> startGame({SandboxOutcome outcome = SandboxOutcome.none}) =>
      _request('startGame', {
        'scene': 'Sandbox',
        'message': 'Started from Flutter',
        'outcome': outcome.name,
      });

  Future<void> applySettings({
    required bool audioEnabled,
    Difficulty difficulty = Difficulty.standard,
  }) => _request('applySettings', {
    'audio': audioEnabled ? 'on' : 'off',
    'settings': Settings(
      audioEnabled: audioEnabled,
      difficulty: difficulty,
    ).toJson(),
  });

  @override
  Future<GameLaunchResult> launch({
    SandboxOutcome outcome = SandboxOutcome.none,
    bool testInvalidRequest = false,
  }) async {
    if (_session != null) return GameLaunchResult.failed;
    final session = _SandboxSession();
    _session = session;
    _channel.setMethodCallHandler(_receive);
    var opened = false;

    try {
      _summaryIsCurrent = false;
      _cachedSummary ??= await _localStore?.readCachedSummary();
      final settings = await _localStore?.readSettings() ?? const Settings();
      await _channel.invokeMethod<void>('launch').timeout(replyTimeout);
      opened = true;
      final ready = await session.ready.future.timeout(readyTimeout);
      if (ready == null) return GameLaunchResult.failed;
      final summary = ready.progressSummary;
      if (summary != null) {
        _cachedSummary = summary;
        _summaryIsCurrent = true;
        try {
          await _localStore?.cacheUnitySummary(summary);
        } on FileSystemException {
          // The current snapshot is still available in memory.
        }
      }
      if (kDebugMode && testInvalidRequest) {
        try {
          await _request('invalidDebugType', {});
          throw const BridgeRejected('diagnostic_unexpected_ack');
        } on BridgeRejected catch (error) {
          if (error.code != 'unsupported_type') rethrow;
        }
      }
      await applySettings(
        audioEnabled: settings.audioEnabled,
        difficulty: settings.difficulty,
      );
      await startGame(outcome: outcome);
      return await session.closed.future;
    } on MissingPluginException {
      return GameLaunchResult.unavailable;
    } on PlatformException {
      return GameLaunchResult.failed;
    } on TimeoutException {
      return GameLaunchResult.failed;
    } on BridgeRejected {
      return GameLaunchResult.failed;
    } finally {
      if (opened && !session.closed.isCompleted) {
        try {
          await _channel.invokeMethod<void>('close').timeout(replyTimeout);
        } on PlatformException {
          // Android owns the Activity cleanup if the channel is gone.
        } on MissingPluginException {
          // The host may have detached.
        } on TimeoutException {
          // Android's Activity deadline is independent of Dart.
        }
      }
      _channel.setMethodCallHandler(null);
      _session = null;
    }
  }

  Future<void> _request(String type, Map<String, Object?> payload) async {
    final session = _session;
    if (session == null || !session.canSend) {
      throw const BridgeRejected('not_ready');
    }
    final id = 'flutter_${++_requestNumber}';
    final reply = Completer<BridgeMessage?>();
    session.pending[id] = reply;
    try {
      final wire = jsonEncode({
        'version': BridgeMessage.version,
        'requestId': id,
        'type': type,
        'payload': payload,
      });
      final response = await (() async {
        await _channel.invokeMethod<void>('send', wire);
        return await reply.future;
      })().timeout(replyTimeout);
      if (response == null) throw const BridgeRejected('session_closed');
      if (response.type == BridgeType.error) {
        throw BridgeRejected(response.payload['code']! as String);
      }
    } finally {
      session.pending.remove(id);
    }
  }

  Future<void> _receive(MethodCall call) async {
    final session = _session;
    if (session == null || session.closed.isCompleted) return;
    if (call.method == 'closed') {
      session.close(returned: call.arguments == true && session.returning);
      return;
    }
    final wire = call.arguments;
    if (call.method != 'message' || wire is! String) return;
    final BridgeMessage message;
    try {
      message = BridgeMessage.decode(wire);
    } on FormatException {
      return;
    }

    switch (message.type) {
      case BridgeType.ready:
        if (session.ready.isCompleted) return;
        session.ready.complete(message);
        session.canSend = true;
      case BridgeType.ack:
      case BridgeType.error:
        final reply = session.pending[message.requestId];
        if (reply == null || reply.isCompleted) return;
        reply.complete(message);
      case BridgeType.startGame:
      case BridgeType.applySettings:
        return;
      case BridgeType.returnToMenu:
        if (!session.canSend) return;
        session.canSend = false;
        session.returning = true;
      case BridgeType.gameStarted:
      case BridgeType.progressUpdated:
      case BridgeType.chapterCompleted:
      case BridgeType.playerDied:
        if (!session.canSend ||
            session.events.length >= 256 ||
            !session.events.add(message.requestId)) {
          return;
        }
    }
    _events.add(message);
  }
}

class _SandboxSession {
  final ready = Completer<BridgeMessage?>();
  final closed = Completer<GameLaunchResult>();
  final pending = <String, Completer<BridgeMessage?>>{};
  final events = <String>{};
  bool canSend = false;
  bool returning = false;

  void close({required bool returned}) {
    canSend = false;
    if (!ready.isCompleted) ready.complete(null);
    for (final reply in pending.values) {
      if (!reply.isCompleted) reply.complete(null);
    }
    closed.complete(
      returned ? GameLaunchResult.returned : GameLaunchResult.failed,
    );
  }
}
