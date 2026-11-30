import 'dart:async';
import 'dart:convert';

import 'package:flutter/services.dart';
import 'package:flutter_app/main.dart';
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
    final response = Completer<String>();
    MethodCall? request;
    messenger.setMockMethodCallHandler(channel, (call) {
      request = call;
      return response.future;
    });
    addTearDown(() => messenger.setMockMethodCallHandler(channel, null));

    await tester.pumpWidget(
      const BeyondTheSilenceApp(gameBridge: AndroidSandboxBridge()),
    );
    await tester.tap(find.text('Launch Unity'));
    await tester.pump();

    expect(request?.method, 'launch');
    expect(jsonDecode(request!.arguments as String), {
      'scene': 'Sandbox',
      'message': 'Started from Flutter',
    });
    expect(find.text('Launching Unity…'), findsOneWidget);

    response.complete('returned');
    await tester.pumpAndSettle();
    expect(find.text('Returned from Unity'), findsOneWidget);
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
