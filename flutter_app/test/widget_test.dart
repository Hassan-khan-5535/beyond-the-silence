import 'dart:async';
import 'dart:convert';

import 'package:flutter/services.dart';
import 'package:flutter_app/main.dart';
import 'package:flutter_app/models/bridge_message.dart';
import 'package:flutter_app/models/game_launch_result.dart';
import 'package:flutter_app/services/android_sandbox_bridge.dart';
import 'package:flutter_app/services/game_bridge.dart';
import 'package:flutter_test/flutter_test.dart';

void main() {
  testWidgets('sends the Sandbox payload and displays the native return', (
    tester,
  ) async {
    const channel = MethodChannel('com.beyondthesilence/sandbox');
    final messenger =
        TestDefaultBinaryMessengerBinding.instance.defaultBinaryMessenger;
    final requests = <Map<String, dynamic>>[];
    final bridge = AndroidSandboxBridge();
    final events = <BridgeType>[];
    final subscription = bridge.events.listen(
      (message) => events.add(message.type),
    );
    addTearDown(subscription.cancel);
    messenger.setMockMethodCallHandler(channel, (call) async {
      if (call.method == 'send') {
        final message =
            jsonDecode(call.arguments as String) as Map<String, dynamic>;
        requests.add(message);
        await _callback(
          messenger,
          channel,
          'message',
          _wire(message['requestId'] as String, 'ack'),
        );
      }
      return null;
    });
    addTearDown(() => messenger.setMockMethodCallHandler(channel, null));

    await tester.pumpWidget(BeyondTheSilenceApp(gameBridge: bridge));
    await tester.tap(find.text('Launch Unity'));
    await tester.pump();

    expect(requests, isEmpty);
    expect(await bridge.launch(), GameLaunchResult.failed);
    await expectLater(
      bridge.applySettings(audioEnabled: true),
      throwsA(
        isA<BridgeRejected>().having(
          (error) => error.code,
          'code',
          'not_ready',
        ),
      ),
    );
    await _callback(messenger, channel, 'message', 'malformed');
    expect(requests, isEmpty);
    await _callback(
      messenger,
      channel,
      'message',
      _wire('unity_1', 'ready', {
        'scene': 'Sandbox',
        'progressSummary': {
          'version': 1,
          'revision': 42,
          'completedChapters': ['chapter_01'],
          'lastRunId': null,
        },
      }),
    );
    await tester.pump();
    expect(bridge.cachedSummary?.revision, 42);
    expect(bridge.summaryIsCurrent, isTrue);
    expect(requests.map((message) => message['type']), [
      'applySettings',
      'startGame',
    ]);
    expect(requests.last['version'], 1);
    expect(requests.last['payload'], {
      'scene': 'Sandbox',
      'message': 'Started from Flutter',
      'outcome': 'none',
    });
    expect(find.text('Launching Unity…'), findsOneWidget);

    final started = _wire('unity_2', 'gameStarted', {'scene': 'Sandbox'});
    await _callback(messenger, channel, 'message', started);
    await _callback(messenger, channel, 'message', started);
    await _callback(
      messenger,
      channel,
      'message',
      _wire('unity_3', 'returnToMenu', {'reason': 'back'}),
    );
    await _callback(messenger, channel, 'closed', true);
    await tester.pumpAndSettle();
    expect(find.text('Returned from Unity'), findsOneWidget);
    expect(
      events.where((type) => type == BridgeType.gameStarted),
      hasLength(1),
    );

    await tester.tap(find.text('Launch Unity'));
    await tester.pump();
    await _callback(
      messenger,
      channel,
      'message',
      _wire('unity_1', 'ready', {'scene': 'Sandbox'}),
    );
    await tester.pump();
    expect(requests, hasLength(4));
    expect(bridge.cachedSummary?.revision, 42);
    expect(bridge.summaryIsCurrent, isFalse);
    await _callback(
      messenger,
      channel,
      'message',
      _wire('unity_2', 'returnToMenu', {'reason': 'button'}),
    );
    await _callback(messenger, channel, 'closed', true);
    await tester.pumpAndSettle();
    expect(find.text('Returned from Unity'), findsOneWidget);
  });

  testWidgets('a missing readiness signal times out and closes the Activity', (
    tester,
  ) async {
    const channel = MethodChannel('com.beyondthesilence/sandbox');
    final messenger =
        TestDefaultBinaryMessengerBinding.instance.defaultBinaryMessenger;
    final calls = <String>[];
    messenger.setMockMethodCallHandler(channel, (call) async {
      calls.add(call.method);
      return null;
    });
    addTearDown(() => messenger.setMockMethodCallHandler(channel, null));
    final bridge = AndroidSandboxBridge(
      readyTimeout: const Duration(milliseconds: 30),
    );
    final result = bridge.launch();
    await tester.pump();
    await tester.pump(const Duration(milliseconds: 40));
    expect(await result, GameLaunchResult.failed);
    expect(calls, ['launch', 'close']);
  });

  testWidgets('an unrelated acknowledgment cannot prevent a request timeout', (
    tester,
  ) async {
    const channel = MethodChannel('com.beyondthesilence/sandbox');
    final messenger =
        TestDefaultBinaryMessengerBinding.instance.defaultBinaryMessenger;
    final calls = <String>[];
    messenger.setMockMethodCallHandler(channel, (call) async {
      calls.add(call.method);
      return null;
    });
    addTearDown(() => messenger.setMockMethodCallHandler(channel, null));
    final bridge = AndroidSandboxBridge(
      replyTimeout: const Duration(milliseconds: 30),
    );
    final result = bridge.launch();
    await tester.pump();
    await _callback(
      messenger,
      channel,
      'message',
      _wire('unity_1', 'ready', {'scene': 'Sandbox'}),
    );
    await tester.pump();
    await _callback(messenger, channel, 'message', _wire('wrong_id', 'ack'));
    await tester.pump(const Duration(milliseconds: 40));
    expect(await result, GameLaunchResult.failed);
    expect(calls, ['launch', 'send', 'close']);
  });

  test('bridge decoder rejects malformed envelopes and invalid values', () {
    for (final bad in [
      '{',
      '[]',
      _wire('', 'ack'),
      _wire('request', 'unknown'),
      _wire('request', 'ready'),
      _wire('request', 'applySettings', {'audio': true}),
      _wire('request', 'progressUpdated', {'scene': 'Sandbox', 'percent': 101}),
      _wire('request', 'ack').replaceFirst('"version":1', '"version":99'),
    ]) {
      expect(() => BridgeMessage.decode(bad), throwsFormatException);
    }
    final message = BridgeMessage.decode(
      _wire('request', 'error', {'code': 'unsupported_type'}),
    );
    expect(message.requestId, 'request');
    expect(message.type, BridgeType.error);
  });

  testWidgets('landscape shell reports that the placeholder is unavailable', (
    tester,
  ) async {
    tester.view.devicePixelRatio = 1;
    tester.view.physicalSize = const Size(640, 360);
    addTearDown(tester.view.resetPhysicalSize);
    addTearDown(tester.view.resetDevicePixelRatio);

    await tester.pumpWidget(const BeyondTheSilenceApp());

    expect(find.text('Beyond the Silence'), findsOneWidget);
    expect(find.text('Waiting for launch'), findsOneWidget);
    await tester.tap(find.text('Launch Unity'));
    await tester.pumpAndSettle();

    expect(find.text('Unity integration is unavailable'), findsOneWidget);
    expect(tester.takeException(), isNull);
  });

  testWidgets('navigates to About and back', (tester) async {
    tester.view.devicePixelRatio = 1;
    tester.view.physicalSize = const Size(360, 640);
    addTearDown(tester.view.resetPhysicalSize);
    addTearDown(tester.view.resetDevicePixelRatio);
    await tester.pumpWidget(const BeyondTheSilenceApp());

    await tester.tap(find.text('About'));
    await tester.pumpAndSettle();
    expect(find.textContaining('works offline'), findsOneWidget);

    await tester.pageBack();
    await tester.pumpAndSettle();
    expect(find.text('Launch Unity'), findsOneWidget);
  });

  testWidgets('awaits the injected bridge and prevents duplicate launches', (
    tester,
  ) async {
    final response = Completer<GameLaunchResult>();
    var launchCount = 0;
    final bridge = _FakeGameBridge(() {
      launchCount++;
      return response.future;
    });
    await tester.pumpWidget(BeyondTheSilenceApp(gameBridge: bridge));
    final launchButton = find.text('Launch Unity');

    await tester.tap(launchButton);
    await tester.tap(launchButton);
    await tester.pump();
    expect(launchCount, 1);
    expect(find.text('Launching Unity…'), findsOneWidget);

    response.complete(GameLaunchResult.launched);
    await tester.pumpAndSettle();
    expect(find.text('Unity launched'), findsOneWidget);
  });

  testWidgets('reports a bridge failure and allows retry', (tester) async {
    var launchCount = 0;
    final bridge = _FakeGameBridge(() async {
      if (launchCount++ == 0) {
        throw StateError('Launch failed');
      }
      return GameLaunchResult.launched;
    });
    await tester.pumpWidget(BeyondTheSilenceApp(gameBridge: bridge));

    await tester.tap(find.text('Launch Unity'));
    await tester.pumpAndSettle();
    expect(find.text('Unity launch failed. Try again.'), findsOneWidget);

    await tester.tap(find.text('Launch Unity'));
    await tester.pumpAndSettle();
    expect(find.text('Unity launched'), findsOneWidget);
  });
}

class _FakeGameBridge implements GameBridge {
  const _FakeGameBridge(this.onLaunch);

  final Future<GameLaunchResult> Function() onLaunch;

  @override
  Future<GameLaunchResult> launch() => onLaunch();
}

String _wire(
  String id,
  String type, [
  Map<String, Object?> payload = const {},
]) => jsonEncode({
  'version': 1,
  'requestId': id,
  'type': type,
  'payload': payload,
});

Future<void> _callback(
  TestDefaultBinaryMessenger messenger,
  MethodChannel channel,
  String method,
  Object? arguments,
) => messenger.handlePlatformMessage(
  channel.name,
  const StandardMethodCodec().encodeMethodCall(MethodCall(method, arguments)),
  null,
);
