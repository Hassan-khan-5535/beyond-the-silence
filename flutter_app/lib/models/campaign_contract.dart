enum ChapterId {
  chapter01('chapter_01'),
  chapter02('chapter_02'),
  chapter03('chapter_03'),
  chapter04('chapter_04'),
  chapter05('chapter_05'),
  chapter06('chapter_06');

  const ChapterId(this.wireName);
  final String wireName;

  static ChapterId decode(Object? value) =>
      values.where((chapter) => chapter.wireName == value).firstOrNull ??
      (throw const FormatException('Invalid chapter ID'));
}

class RunId {
  RunId._(this.value);

  static final _pattern = RegExp(
    r'^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$',
  );
  final String value;

  factory RunId.decode(Object? value) {
    if (value is! String ||
        _pattern.stringMatch(value) != value ||
        value == '00000000-0000-0000-0000-000000000000') {
      throw const FormatException('Invalid run ID');
    }
    return RunId._(value);
  }
}

enum Difficulty { story, standard, survival }

const campaignDataVersion = 1;

Map<String, Object?> _versionedObject(Object? value) {
  if (value is! Map<String, Object?> ||
      value['version'] is! int ||
      value['version'] != campaignDataVersion) {
    throw const FormatException('Unsupported campaign data version');
  }
  return value;
}

class Settings {
  const Settings({
    this.audioEnabled = true,
    this.difficulty = Difficulty.standard,
  });

  final bool audioEnabled;
  final Difficulty difficulty;

  factory Settings.decode(Object? value) {
    final json = _versionedObject(value);
    final audio = json['audioEnabled'];
    final difficulty = Difficulty.values
        .where((difficulty) => difficulty.name == json['difficulty'])
        .firstOrNull;
    if (audio is! bool || difficulty == null) {
      throw const FormatException('Invalid settings');
    }
    return Settings(audioEnabled: audio, difficulty: difficulty);
  }

  Map<String, Object?> toJson() => {
    'version': campaignDataVersion,
    'audioEnabled': audioEnabled,
    'difficulty': difficulty.name,
  };
}

class ProgressSummary {
  ProgressSummary._(this.revision, List<ChapterId> chapters, this.lastRunId)
    : completedChapters = List.unmodifiable(chapters);

  final int revision;
  final List<ChapterId> completedChapters;
  final RunId? lastRunId;

  factory ProgressSummary.decode(Object? value) {
    final json = _versionedObject(value);
    final revision = json['revision'];
    final chapters = json['completedChapters'];
    if (revision is! int ||
        revision < 0 ||
        revision > 9007199254740991 ||
        chapters is! List ||
        !json.containsKey('lastRunId')) {
      throw const FormatException('Invalid progress summary');
    }
    final completed = chapters.map(ChapterId.decode).toList();
    if (completed.toSet().length != completed.length) {
      throw const FormatException('Duplicate completed chapter');
    }
    final run = json['lastRunId'];
    return ProgressSummary._(
      revision,
      completed,
      run == null ? null : RunId.decode(run),
    );
  }

  Map<String, Object?> toJson() => {
    'version': campaignDataVersion,
    'revision': revision,
    'completedChapters': completedChapters
        .map((chapter) => chapter.wireName)
        .toList(),
    'lastRunId': lastRunId?.value,
  };
}
