import 'package:flutter/material.dart';

import 'screens/home_screen.dart';
import 'services/android_sandbox_bridge.dart';
import 'services/game_bridge.dart';
import 'theme/app_theme.dart';

void main() {
  runApp(
    BeyondTheSilenceApp(gameBridge: AndroidSandboxBridge.withLocalStorage()),
  );
}

class BeyondTheSilenceApp extends StatelessWidget {
  const BeyondTheSilenceApp({
    super.key,
    this.gameBridge = const PlaceholderGameBridge(),
  });

  final GameBridge gameBridge;

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'Beyond the Silence',
      theme: appTheme,
      home: HomeScreen(gameBridge: gameBridge),
    );
  }
}
