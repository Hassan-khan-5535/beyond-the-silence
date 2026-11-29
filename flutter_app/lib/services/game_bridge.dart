import '../models/game_launch_result.dart';

/// Requests a game launch from the host.
abstract interface class GameBridge {
  Future<GameLaunchResult> launch();
}

class PlaceholderGameBridge implements GameBridge {
  const PlaceholderGameBridge();

  @override
  Future<GameLaunchResult> launch() async => GameLaunchResult.unavailable;
}
