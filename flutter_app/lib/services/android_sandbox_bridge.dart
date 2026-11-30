import 'dart:convert';

import 'package:flutter/services.dart';

import '../models/game_launch_result.dart';
import 'game_bridge.dart';

class AndroidSandboxBridge implements GameBridge {
  const AndroidSandboxBridge();

  static const _channel = MethodChannel('com.beyondthesilence/sandbox');

  @override
  Future<GameLaunchResult> launch() async {
    final payload = jsonEncode({
      'scene': 'Sandbox',
      'message': 'Started from Flutter',
    });
    try {
      final response = await _channel.invokeMethod<String>('launch', payload);
      return response == 'returned'
          ? GameLaunchResult.returned
          : GameLaunchResult.failed;
    } on MissingPluginException {
      return GameLaunchResult.unavailable;
    }
  }
}
