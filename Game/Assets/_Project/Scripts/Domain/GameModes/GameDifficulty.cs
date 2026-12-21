using System;

namespace Minecraft.Domain.GameModes
{
    /// <summary>
    /// Bốn mức độ khó chuẩn Minecraft Java (Peaceful / Easy / Normal / Hard).
    /// </summary>
    public enum GameDifficulty : byte
    {
        Peaceful = 0,
        Easy = 1,
        Normal = 2,
        Hard = 3
    }

    /// <summary>
    /// Hồ sơ thông số sinh tồn tương ứng với từng mức <see cref="GameDifficulty"/> (Value Object thuần C#).
    /// </summary>
    public readonly struct GameDifficultyProfile
    {
        public GameDifficulty Difficulty { get; }
        public string DisplayName { get; }
        public bool AllowHostileSpawns { get; }
        public int MaxHostileMobs { get; }
        public float HostileDamageMultiplier { get; }
        public float HungerDrainIntervalSeconds { get; }

        private GameDifficultyProfile(
            GameDifficulty difficulty,
            string displayName,
            bool allowHostileSpawns,
            int maxHostileMobs,
            float hostileDamageMultiplier,
            float hungerDrainIntervalSeconds)
        {
            Difficulty = difficulty;
            DisplayName = displayName;
            AllowHostileSpawns = allowHostileSpawns;
            MaxHostileMobs = maxHostileMobs;
            HostileDamageMultiplier = hostileDamageMultiplier;
            HungerDrainIntervalSeconds = hungerDrainIntervalSeconds;
        }

        public static GameDifficultyProfile For(GameDifficulty difficulty)
        {
            switch (difficulty)
            {
                case GameDifficulty.Peaceful:
                    return new GameDifficultyProfile(GameDifficulty.Peaceful, "Peaceful", allowHostileSpawns: false, maxHostileMobs: 0, hostileDamageMultiplier: 0f, hungerDrainIntervalSeconds: 0f);
                case GameDifficulty.Easy:
                    return new GameDifficultyProfile(GameDifficulty.Easy, "Easy", allowHostileSpawns: true, maxHostileMobs: 6, hostileDamageMultiplier: 0.67f, hungerDrainIntervalSeconds: 120f);
                case GameDifficulty.Hard:
                    return new GameDifficultyProfile(GameDifficulty.Hard, "Hard", allowHostileSpawns: true, maxHostileMobs: 14, hostileDamageMultiplier: 1.67f, hungerDrainIntervalSeconds: 60f);
                default:
                    return new GameDifficultyProfile(GameDifficulty.Normal, "Normal", allowHostileSpawns: true, maxHostileMobs: 10, hostileDamageMultiplier: 1.0f, hungerDrainIntervalSeconds: 90f);
            }
        }

        public static GameDifficulty ParseOrDefault(string raw)
        {
            if (!string.IsNullOrWhiteSpace(raw) && Enum.TryParse(raw.Trim(), ignoreCase: true, out GameDifficulty parsed))
            {
                return parsed;
            }
            return GameDifficulty.Normal;
        }
    }
}
