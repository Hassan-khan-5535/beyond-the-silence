using System;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    public enum HouseDifficulty { Easy = 0, Medium = 1, Hard = 2, ExtraHard = 3 }
    public enum HouseCheckpointPolicy { Standard, Generous, Limited }

    [Serializable]
    public sealed class DifficultyProfile
    {
        [SerializeField] private HouseDifficulty difficulty;
        [Min(.1f)] public float eventFrequency = 1;
        [Min(5)] public float minimumCooldown = 35;
        [Min(5)] public float maximumCooldown = 60;
        [Range(.25f, 1.5f)] public float eventIntensity = 1;
        [Min(.1f)] public float batteryConsumption = 1;
        [Min(0)] public int spareBatteries = 2;
        [Min(0)] public int firstAidKits = 2;
        public bool puzzleHints = true;
        public HouseCheckpointPolicy checkpointPolicy;

        [Header("Reserved for enemy integration")]
        [Min(.1f)] public float enemyMovementSpeed = 1;
        [Min(.1f)] public float enemyDetectionRange = 1;
        [Min(.1f)] public float enemyHearingSensitivity = 1;
        [Min(.1f)] public float enemyAggression = 1;
        [Min(.1f)] public float enemyAttackDamage = 1;
        [Min(.1f)] public float enemySearchDuration = 1;

        public HouseDifficulty Difficulty => difficulty;

        internal DifficultyProfile(HouseDifficulty difficulty) => this.difficulty = difficulty;
    }

    [CreateAssetMenu(menuName = "Beyond the Silence/House Difficulty")]
    public sealed class DifficultyConfig : ScriptableObject
    {
        [SerializeField] private DifficultyProfile[] profiles =
        {
            new(HouseDifficulty.Easy)
            {
                eventFrequency = .72f, minimumCooldown = 60, maximumCooldown = 90,
                eventIntensity = .78f, batteryConsumption = .72f,
                checkpointPolicy = HouseCheckpointPolicy.Generous,
                enemyMovementSpeed = .85f, enemyDetectionRange = .8f, enemyHearingSensitivity = .7f,
                enemyAggression = .7f, enemyAttackDamage = .75f, enemySearchDuration = .7f
            },
            new(HouseDifficulty.Medium),
            new(HouseDifficulty.Hard)
            {
                eventFrequency = 1.2f, minimumCooldown = 25, maximumCooldown = 40,
                eventIntensity = 1.16f, batteryConsumption = 1.25f, spareBatteries = 1, firstAidKits = 1,
                puzzleHints = false, checkpointPolicy = HouseCheckpointPolicy.Limited,
                enemyMovementSpeed = 1.12f, enemyDetectionRange = 1.15f, enemyHearingSensitivity = 1.2f,
                enemyAggression = 1.25f, enemyAttackDamage = 1.2f, enemySearchDuration = 1.3f
            },
            new(HouseDifficulty.ExtraHard)
            {
                eventFrequency = 2.15f, minimumCooldown = 15, maximumCooldown = 30,
                eventIntensity = 1.50f, batteryConsumption = 1.55f, spareBatteries = 1, firstAidKits = 0,
                puzzleHints = false, checkpointPolicy = HouseCheckpointPolicy.Limited,
                enemyMovementSpeed = 1.23f, enemyDetectionRange = 1.3f, enemyHearingSensitivity = 1.4f,
                enemyAggression = 1.5f, enemyAttackDamage = 1.4f, enemySearchDuration = 1.6f
            }
        };

        internal static readonly DifficultyProfile MediumBaseline = new(HouseDifficulty.Medium);

        public DifficultyProfile Get(HouseDifficulty difficulty)
        {
            DifficultyProfile medium = MediumBaseline;
            foreach (var profile in profiles)
            {
                if (profile == null) continue;
                if (profile.Difficulty == difficulty) return profile;
                if (profile.Difficulty == HouseDifficulty.Medium) medium = profile;
            }
            return medium;
        }

        public static string Identifier(HouseDifficulty difficulty) => difficulty switch
        {
            HouseDifficulty.Easy => "easy",
            HouseDifficulty.Hard => "hard",
            HouseDifficulty.ExtraHard => "extra_hard",
            _ => "medium"
        };

        public static HouseDifficulty FromIdentifier(string identifier) => identifier switch
        {
            "easy" => HouseDifficulty.Easy,
            "hard" => HouseDifficulty.Hard,
            "extra_hard" => HouseDifficulty.ExtraHard,
            _ => HouseDifficulty.Medium
        };
    }
}
