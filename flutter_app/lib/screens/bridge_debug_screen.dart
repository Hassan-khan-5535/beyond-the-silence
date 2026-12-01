import 'dart:async';

import 'package:flutter/material.dart';

import '../models/bridge_message.dart';
import '../services/android_sandbox_bridge.dart';

class BridgeDebugScreen extends StatefulWidget {
  const BridgeDebugScreen({super.key, required this.bridge});

  final AndroidSandboxBridge bridge;

  @override
  State<BridgeDebugScreen> createState() => _BridgeDebugScreenState();
}

class _BridgeDebugScreenState extends State<BridgeDebugScreen> {
  final _lines = <String>[];
  late final StreamSubscription<BridgeMessage> _subscription;
  bool _running = false;
  String? _result;

  @override
  void initState() {
    super.initState();
    _subscription = widget.bridge.events.listen((message) {
      final code = message.payload['code'];
      setState(() {
        if (_lines.length == 40) _lines.removeAt(0);
        _lines.add(
          '${message.type.name} · ${message.requestId}'
          '${code == null ? '' : ' · $code'}',
        );
      });
    });
  }

  Future<void> _run(SandboxOutcome outcome, {bool invalid = false}) async {
    if (_running) return;
    setState(() {
      _running = true;
      _result = null;
      _lines.clear();
    });
    final result = await widget.bridge.launch(
      outcome: outcome,
      testInvalidRequest: invalid,
    );
    if (!mounted) return;
    setState(() {
      _running = false;
      _result = result.name;
    });
  }

  @override
  void dispose() {
    unawaited(_subscription.cancel());
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Unity bridge diagnostics')),
      body: SafeArea(
        child: ListView(
          padding: const EdgeInsets.all(24),
          children: [
            Wrap(
              spacing: 12,
              runSpacing: 8,
              children: [
                FilledButton(
                  onPressed: _running
                      ? null
                      : () => _run(SandboxOutcome.complete),
                  child: const Text('Mock chapter completion'),
                ),
                FilledButton(
                  onPressed: _running ? null : () => _run(SandboxOutcome.die),
                  child: const Text('Mock player death'),
                ),
                OutlinedButton(
                  onPressed: _running
                      ? null
                      : () => _run(SandboxOutcome.none, invalid: true),
                  child: const Text('Test invalid message'),
                ),
              ],
            ),
            if (_result case final result?) Text('Activity result · $result'),
            for (final line in _lines) SelectableText(line),
          ],
        ),
      ),
    );
  }
}
