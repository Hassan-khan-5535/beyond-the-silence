import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';

import '../models/game_launch_result.dart';
import '../services/android_sandbox_bridge.dart';
import '../services/game_bridge.dart';
import '../widgets/launch_status.dart';
import 'about_screen.dart';
import 'bridge_debug_screen.dart';

class HomeScreen extends StatefulWidget {
  const HomeScreen({super.key, required this.gameBridge});

  final GameBridge gameBridge;

  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  GameLaunchResult? _lastLaunch;
  bool _launching = false;

  String get _statusMessage {
    if (_launching) {
      return 'Launching Unity…';
    }
    return switch (_lastLaunch) {
      null => 'Waiting for launch',
      GameLaunchResult.launched => 'Unity launched',
      GameLaunchResult.returned => 'Returned from Unity',
      GameLaunchResult.unavailable => 'Unity integration is unavailable',
      GameLaunchResult.failed => 'Unity launch failed. Try again.',
    };
  }

  Future<void> _launchUnity() async {
    if (_launching) {
      return;
    }
    setState(() => _launching = true);

    GameLaunchResult result;
    try {
      result = await widget.gameBridge.launch();
    } catch (_) {
      result = GameLaunchResult.failed;
    }
    if (!mounted) {
      return;
    }
    setState(() {
      _lastLaunch = result;
      _launching = false;
    });
  }

  @override
  Widget build(BuildContext context) {
    final bridge = widget.gameBridge;
    final title = Text(
      'Beyond the Silence',
      style: Theme.of(context).textTheme.displaySmall,
    );
    final actions = Column(
      mainAxisSize: MainAxisSize.min,
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        LaunchStatus(message: _statusMessage),
        const SizedBox(height: 16),
        FilledButton.icon(
          onPressed: _launching ? null : _launchUnity,
          icon: const Icon(Icons.play_arrow),
          label: const Text('Launch Unity'),
        ),
        TextButton(
          onPressed: () => Navigator.of(context).push<void>(
            MaterialPageRoute<void>(builder: (_) => const AboutScreen()),
          ),
          child: const Text('About'),
        ),
        if (kDebugMode && bridge is AndroidSandboxBridge)
          TextButton(
            onPressed: _launching
                ? null
                : () => Navigator.of(context).push<void>(
                    MaterialPageRoute<void>(
                      builder: (_) => BridgeDebugScreen(bridge: bridge),
                    ),
                  ),
            child: const Text('Bridge diagnostics'),
          ),
      ],
    );

    return Scaffold(
      body: SafeArea(
        child: Center(
          child: SingleChildScrollView(
            padding: const EdgeInsets.all(24),
            child: ConstrainedBox(
              constraints: const BoxConstraints(maxWidth: 760),
              child: LayoutBuilder(
                builder: (context, constraints) {
                  if (constraints.maxWidth < 560) {
                    return Column(
                      mainAxisSize: MainAxisSize.min,
                      crossAxisAlignment: CrossAxisAlignment.stretch,
                      children: [title, const SizedBox(height: 24), actions],
                    );
                  }
                  return Row(
                    children: [
                      Expanded(child: title),
                      const SizedBox(width: 32),
                      Expanded(child: actions),
                    ],
                  );
                },
              ),
            ),
          ),
        ),
      ),
    );
  }
}
